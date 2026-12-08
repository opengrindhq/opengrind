## Pattern

Interval dynamic programming over consecutive runs of keys, where each run is solved from its smaller parts.

## Key insight

Once a root is chosen, the keys on each side form a smaller problem of the same kind. Every key on those sides goes one level deeper, which adds the run's frequency sum once more. So each run needs only its best split, and every shorter run can be solved first.

## Questions that lead there

1. If you fix one key as the root, what happens to the keys on either side?
2. How many different trees could there be for 200 keys? Can you check them all?
3. Does each side of the root look like a smaller version of the same question?
4. What do you need to know about each smaller run of consecutive keys?
5. Which runs must be solved before a longer run?
6. How does the cost of a run change when you place it under a new root?

## Traps

- **Picking the heaviest key as root.** Ask whether a heavy key at the top always helps. Let them run `heaviest-root-trap`.
- **Picking the middle key as root.** Ask what the search counts say about the shape. Let them run `median-root-trap`.
- **Forgetting the level shift.** Ask how much deeper the keys on each side go. Let them run `two-keys`.
- **Empty sides.** An empty side costs nothing. Ask what your code does with a run that has no keys. Let them run `single-zero`.

## Prerequisites

- Binary search trees and what a level means in a tree.
- Filling a table of smaller answers before larger ones.
- Prefix sums, so any range sum takes one step.
