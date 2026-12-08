## Move each character to the front

Go through positions 1 to n - 1. At each one, take that character out and insert it at the front. After position i is handled, the first i + 1 characters are in reverse order, so at the end the whole list is reversed. This is correct and all in place, but every insert at the front shifts the characters before it. That is O(n^2) time, with O(1) extra space.

## Copy and write back

Build a reversed copy with a slice, then write it back into the original list. This is O(n) time, but it uses O(n) extra memory, so it fails the limit on extra space. Assigning the copy to the parameter name would not change the caller's list at all.

## Swap from both ends

Keep a marker at the start and one at the end. Swap the two characters they point at. Then move the start marker one step right and the end marker one step left. Stop when the start marker is no longer left of the end marker.

Take `s = ["s", "t", "o", "p"]`:

| Start marker | End marker | Swap | List after |
|---|---|---|---|
| 0 (s) | 3 (p) | s and p swap | p, t, o, s |
| 1 (t) | 2 (o) | t and o swap | p, o, t, s |
| 2 | 1 | markers have crossed, stop | p, o, t, s |

Each character is moved once, so the time is O(n). Only two markers are kept, so the extra space is O(1). This is the answer to give in an interview.
