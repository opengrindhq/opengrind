## Pattern

A window over sorted values, where the window's cost to become equal grows as it widens and the left end only moves forward.

## Key insight

After sorting, the cheapest way to make a group equal is to raise every value in it to the largest one. So the cost of a window is its size times its largest value, minus its sum. Growing the window to the right only makes this cost go up, so the left end can only move one way.

## Questions that lead there

1. If you pick one target value, which other values are cheapest to raise to it?
2. Why would raising values that are far from the target be a bad choice?
3. Once the values are in order, which elements sit near one another?
4. As you add a larger value to a group, does the cost go up or down?
5. So when the cost is too high, which end of the group should you give up?
6. Does the group ever need to get smaller from the right?

## Traps

- **Forgetting to sort.** Ask what the window thinks of a small value next to a large one that is far away. Let them run `unsorted-run`.
- **Stopping one short of the budget.** Ask whether the whole budget can be spent. Let them run `exact-budget`.

## Prerequisites

- Sorting and a single pass with two indices.
- Running sums, and the cost of raising a group to a common value.
