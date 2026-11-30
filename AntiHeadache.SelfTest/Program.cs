using FFXIVClientStructs.FFXIV.Client.Game;
using AntiHeadache;

const uint listed = 0x10000001, other = 0x10000002;
ushort[] ids = [1199, 1985];
var slots = new StatusManager().Status.ToArray();
Check(slots.Length == 60, "BuffFilter reserves 60 slots");

void Set(int i, ushort id, uint source) { slots[i].StatusId = id; slots[i].SourceObject.ObjectId = source; slots[i].RemainingTime = 30; }
void Reset() { Array.Clear(slots); Set(0, 48, listed); Set(3, 1199, listed); Set(7, 1199, other); Set(59, 1985, listed); }
var saved = new ushort[60];
bool isListed(uint id) => id == listed;

Reset();
Check(StatusMask.Hide(slots, saved, ids, isListed) == 2, "hides exactly the two Pelotons from the listed player");
Check(slots[3].StatusId == 0 && slots[59].StatusId == 0, "both blanked, last slot included");
Check(slots[0].StatusId == 48, "other buff from the listed player stays");
Check(slots[7].StatusId == 1199, "Peloton from someone else stays");

var inner = new ushort[60];
Check(StatusMask.Hide(slots, inner, ids, isListed) == 0, "nested hook hides nothing twice");
StatusMask.Restore(slots, inner);
Check(slots[3].StatusId == 0, "nested restore leaves the outer mask alone");

Set(59, 50, other);
StatusMask.Restore(slots, saved);
Check(slots[3].StatusId == 1199 && slots[3].RemainingTime == 30 && slots[3].SourceObject.ObjectId == listed, "buff fully restored");
Check(slots[59].StatusId == 50, "status written meanwhile is kept");

Reset();
Check(StatusMask.Hide(slots, saved, ids, _ => false) == 0 && slots[3].StatusId == 1199, "empty list changes nothing");

Reset();
var before = slots.ToArray();
try { StatusMask.Hide(slots, saved, ids, isListed); throw new InvalidOperationException(); }
catch (InvalidOperationException) { StatusMask.Restore(slots, saved); }
Check(slots.Select(s => s.StatusId).SequenceEqual(before.Select(s => s.StatusId)), "restored after an exception");

// A lookup that throws halfway must not leave earlier slots blanked.
Reset();
var calls = 0;
try { StatusMask.Hide(slots, saved, ids, _ => ++calls > 1 ? throw new InvalidOperationException() : true); }
catch (InvalidOperationException) { StatusMask.Restore(slots, saved); }
Check(slots[3].StatusId == 1199, "restored when the lookup throws halfway");

Console.WriteLine("All checks passed.");

static void Check(bool ok, string what)
{
    if (!ok) { Console.Error.WriteLine($"FAILED: {what}"); Environment.Exit(1); }
    Console.WriteLine($"ok: {what}");
}
