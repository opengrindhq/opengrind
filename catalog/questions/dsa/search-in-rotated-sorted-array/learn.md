## Pattern

Binary search where each step decides which half to keep, using the order that is still inside the list.

## Key insight

After the rotation, at least one side of the middle is still in increasing order. Find that side, then check whether the target lies between its two ends. If it does, the target can only be there, so keep it. If it does not, keep the other side. Each pass still discards half the list, so the search stays logarithmic.

## Questions that lead there

1. Before you split, what is still true about the order of the values on each side?
2. Compare the left end with the middle. What does that tell you about the left side?
3. Given a side in order, with its two ends known, how do you test whether the target could be inside it?
4. Once you know the target is inside the ordered side, what can you throw away?
5. Show the scan first, then the split. Which one uses the order of the list?
6. What should the loop do when the window is down to one position?

## Traps

- **Ignoring the rotation.** Ask: "Is the list still sorted from the first position to the last?" Let them run `rotated-pivot-hit`.
- **Excluding the low end of the ordered side.** Ask whether the left end itself can be the target. Let them run `unrotated-hit-first`.
- **Two values only.** Ask what happens when the middle is the only other value. Let them run `two-elements-high`.

## Prerequisites

- Binary search on a sorted list, including the loop bounds.
- Comparing values with less-than and greater-than.
