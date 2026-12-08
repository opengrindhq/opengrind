## Pattern

Sort the values, then find the longest stretch that fits inside a width of K. Removing everything else is the answer.

## Key insight

Once the values are sorted, any set with a range at most K is a run of neighbours. So the best set to keep is the longest run of neighbours whose span is at most K, and the answer is the count of values outside it.

## Questions that lead there

1. Does the original position of each value matter, or only its size?
2. If you keep some values, which two decide the range?
3. Once sorted, are the values you keep next to each other?
4. For a fixed starting value, how far right can the run reach?
5. As the starting value moves right, can the far end of the run move left?
6. So how many steps does one pass need?

## Traps

- **Working in the original order.** Ask whether values that fit together must sit next to each other in the array. Let them run `unsorted-trap`.
- **Strict comparison.** Ask whether a gap equal to K is allowed. Let them run `strict-trap`.
- **Dropping the largest first.** Ask what the low value left behind costs them. Let them run `greedy-trap`.
- **Counting distinct values only.** Ask whether repeated values each count as kept. Copies of the same value all fit together, so all of them stay. Counting each value once would keep one 2 instead of four. Let them run `duplicates-mix`.

## Prerequisites

- Sorting a list and reading it in order.
- Keeping two indices that only move forward.
