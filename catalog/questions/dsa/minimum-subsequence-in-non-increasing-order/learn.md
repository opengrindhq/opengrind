## Pattern

A greedy choice. Take the biggest values first, and stop at the first point where the pick wins.

## Key insight

Picks of the same size can be compared by their sums. The largest numbers of a given size have the largest sum, so they are always the best pick of that size. The question then becomes one scan: the first size that wins is the answer.

## Questions that lead there

1. Can one number win on its own? Which number is the best single candidate?
2. If you need two numbers, which two would you choose?
3. How do you know a pick of a given size is the best one of that size?
4. So in what order should you add numbers, and when do you stop?

## Traps

- **Stopping on a tie.** Ask: "Is equal enough? Read the rule again." Let them run `tie-split`.
- **Taking half the numbers.** Ask: "Does the answer need half the list?" Let them run `one-giant`.

## Prerequisites

- Sorting a list.
- Keeping a running total.
