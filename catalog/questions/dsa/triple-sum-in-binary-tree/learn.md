## Pattern

Write the tree's values in a list and sort it. Then fix one value at a time and search the rest with two pointers from opposite ends.

## Key insight

With the values in order, one sum settles many triples. If the pair at `low` and `high` is too small, `low` already has its largest partner, so it is finished. If the pair is too large, `high` already has its smallest partner, so `high` is finished.

## Questions that lead there

1. Show `question`. Do the three nodes have to touch? What does a sum need from each node?
2. So what can you write down before you search? Show `collect`.
3. How would you find the three values with no cleverness at all? Show `every-triple`, then step through it. How many triples does one sum settle?
4. How many triples do 1,000 nodes have?
5. If you fix one of the three values, what must the other two make?
6. Put the values in order. Show only the first stage of `one-fixed`. The two ends make 6 + 14 = 20, more than 15. Which other pairs must be too large as well? Then step on to check.
7. Stop before the last stage. The pair left is 6 + 8 = 14, less than 15. Which value is finished now, and why? Then show it.
8. Show `sweep`, then step through it. Why does `low` move up every time? How many triples were ruled out with no sum?
9. Why does `low` start just after the fixed value?
10. Must the root be one of the three? Show `always-root`, then step through it.

## Traps

- **Using one node twice.** Ask whether a single 5 can count three times. Let them run `reuse-trap`.
- **Dropping repeated values.** Ask what happens to a second node with the same value. Let them run `dup-trap`.
- **Always using the root.** Ask whether all three nodes can sit below the root. Let them run `root-trap`.
- **Trying every triple.** Ask how many triples 1,000 nodes have. Let them run `random-no-answer`, which runs out of time in Python.

## Prerequisites

- Visiting every node of a binary tree, in any order.
- Sorting a list, and finding a pair with a given sum in a sorted list.
