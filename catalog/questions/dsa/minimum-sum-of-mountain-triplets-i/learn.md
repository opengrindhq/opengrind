## Pattern

Fix the middle, and keep the smallest value seen from each end: a prefix minimum and a suffix minimum.

## Key insight

For a fixed middle, the two ends are chosen separately, and the smallest value on each side is the best end. If even that value is not lower than the middle, nothing on that side is.

## Questions that lead there

1. Show `question`. Which three columns would you try first, and what makes them count?
2. How would you find the answer with no cleverness at all? Show `every-triple`, then step through it.
3. Four of those triples have 7 in the middle. Which one of the four did we need?
4. Show `one-middle` up to the two sides. Does the choice on the left change the choice on the right?
5. So which end do you take on each side? Now show the smallest on each side.
6. You know the smallest value left of position 2. How do you get it for position 3? Show `left-pass`, then step through it.
7. Why does each step write its box before its own value joins?
8. What does the same walk from the right give you? Show `right-pass`.
9. With both rows ready, what is left to do for each position? Show `check-middles`, then step through it.
10. If the smallest value on the left is not lower than the middle, could another value there be?

## Traps

- **Checking only one side.** Ask: "Is the right end lower too?" Let them run `rising-run`.
- **Looking only at direct neighbours.** The ends can be anywhere on their side. Let them run `example-1`.
- **Allowing equal values.** The middle must be strictly higher. Let them run `three-equal`.
- **Taking the minimum with a starting answer of -1.** Every real sum is larger, so -1 never goes away. Let them run `example-1`.
- **Returning something else when there is no peak.** Let them run `example-2`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping the smallest value seen so far.
