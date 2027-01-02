## Pattern

One pass over two lists in step, where each place in one list has one partner in the other.

## Key insight

Each knock gap has exactly one stored gap to match. One pair off by more than the tolerance settles the answer, and only a full walk with no failed pair can unlock.

## Questions that lead there

1. Show `question`. The pattern holds gaps. What does the attempt hold?
2. How do you turn two knock times into a knock gap?
3. How many knocks does a pattern of two gaps need? What about a pattern of `n` gaps?
4. Show `count-first` up to the stored gap. Which knock gap has no partner? Then show the gap left alone.
5. The count is right. Which stored gap does the first knock gap have to match?
6. The stored gap is 200 and the knock gap is 215. How much is it off? What if the knock gap were 185?
7. Show `unlock-walk`, then step through it. Why can't we unlock after the first pair?
8. Keep the knocks and lower the tolerance to 20. Show `deny-walk`, then step through it. Why can we stop at a failed pair?
9. Do you need to store all the knock gaps before checking them?
10. What happens when the knocks come too fast? Show `one-sided`, then step through it.

## Traps

- **Only looking for too long.** A knock gap that is too short gives a negative number, which always passes. Let them run `too-fast`: it returns unlock, not deny.
- **Skipping the count.** A loop over the pattern never sees an extra knock. Let them run `too-many-knocks`: it returns unlock, not deny. With too few knocks, as in `too-few-knocks`, the loop reads past the end.
- **Checking times instead of gaps.** Adding the pattern up into knock times lets a late knock hide an early one. Let them run `example-2`: it returns unlock, not deny.
- **Denying at exactly the tolerance.** Off by exactly the tolerance still holds. Let them run `zero-gap-wide-tolerance`: `>=` returns deny, not unlock.

## Prerequisites

- A single pass over an array by position.
- Absolute value.
