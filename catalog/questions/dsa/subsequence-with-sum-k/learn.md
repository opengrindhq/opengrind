## Pattern

Ask which totals can be reached, one number at a time, and keep a yes or no entry for every total.

## Key insight

Whether a total is reachable depends only on the numbers already seen. So a table of yes or no answers, one per total, can be updated number by number. Going downward through the table keeps each number from being used twice.

## Questions that lead there

1. Write the version that tries every group. How many groups are there for 20 numbers?
2. If you know which totals the first few numbers can make, what does one more number add?
3. Why must the update go from the top of the table downward?
4. What is the table's size, and how does that bound the work?
5. A greedy choice takes the biggest number that fits. Why might that block a better answer?

## Traps

- **Greedy biggest.** Ask whether taking the largest number that fits always leads to the right total. Let them run `greedy-trap`.
- **Reusing a number.** Ask whether one number can appear twice in the same group. Let them run `reuse-trap`.

## Prerequisites

- Arrays and nested loops.
- Yes or no tables indexed by a number.
- What a subset or subsequence is, and that a single number counts as one.
