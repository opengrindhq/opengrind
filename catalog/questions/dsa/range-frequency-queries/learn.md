## Pattern

A hash map from each value to the sorted list of its positions, and two binary searches in that list.

## Key insight

One pass from left to right leaves each value's positions in increasing order. So the positions inside a range sit side by side, and their number is the count up to `right` minus the count before `left`.

## Questions that lead there

1. Show `question`. What does each query want, and do the two end indexes count?
2. How would you answer one query with no cleverness at all? Show `scan`, then step through it.
3. The value 5 is not in the array. What did that query cost? What do 100,000 queries like it cost?
4. Which cells in a range did the scan read for nothing? What could you keep for each value instead?
5. Show `collect`, then step through it. Nobody sorts these lists. Why are they in increasing order?
6. You have the positions of 4 in order. Where in that list are the ones inside the range?
7. If you knew how many positions are at most `right`, what would you take away? Show `subtract`, then step through it.
8. How do you count the positions before `left` without reading them all? Show `halve`. The middle position is not before `left`. Which cells does that settle?
9. For the second count, what is the limit, if a position exactly at `right` must count? Step through the rest.
10. What do both counts give when the value has no list?

## Traps

- **Losing the position at the right end.** The second search looks for positions below right, not up to it. Ask whether the last index belongs to the range. Let them run `trap-right-end`.
- **Losing the position at the left end.** The first search counts positions up to left, so one exactly at left is taken away. In the first query of `example-1`, ask which 4 disappears.
- **Looking up a value that has no list.** The code crashes instead of returning 0. Let them run `edge-one-miss`.
- **Walking through the value's list.** It works, but one value may fill the whole array, and then it is the slow scan again. Let them run `large-one-value`.

## Prerequisites

- Hash maps, and lists that grow at the end.
- Binary search in a sorted list.
