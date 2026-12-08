## Pattern

Distinct elements counting and greedy threshold reduction.

## Key insight

The valid threshold condition forces any operation to target all occurrences of the current maximum value and drop them to the next highest value (or `k`). Operations can only decrease numbers, so if any value is less than `k`, reaching `k` is impossible. Otherwise, each unique value strictly above `k` takes exactly one operation to be eliminated.

## Questions that lead there

1. Can an operation ever increase the value of any number in the array?
2. What does the requirement that all numbers greater than h are equal say about which numbers can be changed?
3. In each operation, what is the best choice of h to minimize the total number of operations?
4. How many distinct values strictly greater than k must be eliminated?

## Traps

- **Ignoring impossible cases.** Operations can only reduce values; if any element is strictly less than k, reaching k is impossible and the answer is -1; counting only the larger values fails `has-smaller-element`.
- **Counting k as a required operation.** When k is already present in the array, it does not need to be reduced; counting all distinct elements instead of only those strictly greater than k fails `already-all-k`.
- **Duplicate elements.** Multiple copies of the same maximum value are reduced simultaneously in a single step, tested by `multiple-duplicates-valid`.

## Prerequisites

- Hash sets and frequency tracking.
- Greedy simplification by analyzing invariants.
