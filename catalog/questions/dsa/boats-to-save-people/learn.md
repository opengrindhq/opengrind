## Pattern

Sort, then match from both ends: the heaviest person is always the one who needs a boat.

## Key insight

The heaviest person needs a boat no matter what, so a boat is spent on them every time. The only choice is whether the lightest person rides with them. If they fit together, taking the lightest person now is never worse than waiting, because every later person is at least as heavy. So each step either pairs the two ends or sends the heaviest alone.

## Questions that lead there

1. Who must always get a boat? Why?
2. Who is the best possible partner for the heaviest person?
3. If the lightest person cannot ride with the heaviest, what happens to the lightest?
4. Why does it not matter which light person is left over, once the heaviest has been handled?
5. In what order should the weights be looked at, so each step is quick?

## Traps

- **Pairing sorted neighbours.** Ask which person a heavy one should ride with. Let them run `neighbours-trap`.
- **Treating the limit as exclusive.** Ask whether a boat fits a total equal to its limit. Let them run `limit-equal-trap`.

## Prerequisites

- Sorting an array of numbers.
- Two indices that move toward each other, and when a loop ends.
- A simple exchange argument: why swapping a choice cannot make the answer worse.
