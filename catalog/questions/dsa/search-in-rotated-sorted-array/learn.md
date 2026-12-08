## Pattern

Binary search where each step decides which of the two halves to keep, using the order inside the list.

## Key insight

After the rotation, at least one side of the middle is still in increasing order. Check whether the target lies inside that ordered side, using its two ends. If it does, the target can only be there, so keep that side. If not, the target must be on the other side. Each step still throws away half the list, so the search stays logarithmic.

## Questions that lead there

1. When you split at the middle, what do you know about the values on each side?
2. If the middle value is bigger than the left end, what does that say about the left side?
3. Given an ordered side with known ends, how do you test whether the target could be inside it?
4. What happens to the other side when the target is inside the ordered side?
5. What should the loop do when the two ends have crossed?

## Traps

- **Ignoring the rotation.** Ask: "Is the list still sorted from the first position to the last?" Let them run `rotated-pivot-hit`.
- **Excluding the low end of the ordered side.** Ask whether the left end itself can be the target. Let them run `unrotated-hit-first`.
- **Two values only.** Ask what happens when the middle is the only other value. Let them run `two-elements-high`.

## Prerequisites

- Binary search on a sorted list, including the loop bounds.
- Comparing values with less-than and greater-than.
