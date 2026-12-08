## Pattern

Turn an equal-average question into a question about sums of a fixed count. Then find which sums a fixed number of values can make, one value at a time.

## Key insight

If two groups have the same average, that average is also the average of everything. So a group of k numbers must total exactly k times the overall average. Only sizes up to half the list need checking, because the other group is whatever is left.

## Questions that lead there

1. If two groups share an average, what must that average be for all the numbers together?
2. For a group of k numbers, what total does it need? When is that total a whole number?
3. Why is it enough to check group sizes up to half the list?
4. How many ways are there to split 30 numbers into two groups? Could you check them all?
5. For each group size, which totals can be reached, and how can you build that list one number at a time without using a number twice?

## Traps

- **Equal halves only.** Ask: "Must both groups have the same number of values?" Let them run `trap-halves-only`.
- **Rounding the target.** Ask what a target of 7.67 means for a group's total. Let them run `trap-floor-target`.
- **Equal totals.** Ask whether the groups need the same sum, or the same average. Let them run `trap-sum-half`.

## Prerequisites

- Averages, sums and whole-number division.
- Choosing a subset of items, where each item either goes in or stays out.
