## Pattern

Count the moves from positions alone: the distance each value must travel, less the one swap two travelers share.

## Key insight

The 1 must swap with every entry before it, and the largest value with every entry after it. When the 1 starts after the largest value, one swap between the two is in both counts, so take one off.

## Questions that lead there

1. Show `question`. Which two entries matter, and what may the rest do?
2. How would you get there by hand, with no cleverness? Show `every-swap`, then step through it.
3. How many places did the 1 have to go, and how many did the 4? Why did the run make fewer swaps than that sum?
4. Which entries does the 1 have to get past? Can it pass one without swapping with it?
5. Which entries does the largest value have to get past? Write its count from its position and `n`.
6. Show `count-pairs` and step to the sum. Which pair is in both rows?
7. When does that pair show up twice, and when not? Show `no-shared-pair`.
8. Could any plan use fewer swaps than the cells left?

## Traps

- **Counting the shared swap twice.** Adding the two counts and stopping there. Let them run `crossed-pair`: it gives 5, and 4 is right.
- **Taking one off every time.** If the 1 starts before the largest value, they never swap. Let them run `two-in-order`, where the count goes below zero.
- **Off by one at the back.** The last position is `n - 1`, so `n - position` is one too many. Let them run `sorted-ten`, where nothing needs to move.
- **Measuring the largest value from the front.** Its position is how far it has come, not how far it has to go. Let them run `largest-first`.

## Prerequisites

- Arrays, and positions that count from 0.
- Finding a value with one pass over a list.
