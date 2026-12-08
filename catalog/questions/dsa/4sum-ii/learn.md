## Pattern

Split a four-way search into two pairs, and match one pair's totals against the other's by value.

## Key insight

A tuple sums to zero exactly when its first-pair sum is the negation of its second-pair sum. Once the pairs are matched by value, you only need to know how many times each value occurs.

## Questions that lead there

1. How many combinations are there for four lists of 200 values each?
2. Can you combine two lists into one list of sums without losing any combination?
3. When do two sums cancel out?
4. If a sum occurs three times in one half, how many tuples does it add?
5. So what do you need to store about the first half, and what do you ask for when you reach the second half?

## Traps

- **Keeping each sum once.** Ask what happens when two different positions give the same sum. Let them run `repeated-sums-trap`.
- **Looking up the sum instead of its negation.** Ask which value finishes a sum to zero. Let them run `repeated-sums-trap`.
- **Repeated values in a list.** Ask whether equal values at different positions count as different tuples. Let them run `all-zero-pairs`.

## Prerequisites

- Nested loops and counting how often something occurs.
- Looking up values by key in a map.
