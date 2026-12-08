## Pattern

Running prefix extreme tracking in a single linear scan.

## Key insight

For each element treated as the second value in a pair, the best preceding value is always the prefix minimum. Keeping a running minimum decouples the pair search into an O(n) pass.

## Questions that lead there

1. For a fixed element at index j, which previous element maximizes the difference nums[j] - nums[i]?
2. Can you know the minimum of all elements to the left of index j without re-scanning?
3. What should be returned when the array never increases?

## Traps

- **Returning zero on failure.** Returning 0 instead of -1 when elements are strictly decreasing fails `strictly-decreasing`.
- **Finding global minimum first.** Relying on the global minimum fails when that minimum appears at the very end of the array, failing `global-min-at-end`.
- **Equal adjacent elements.** Treating equal values as a valid increasing pair fails `two-equal`.

## Prerequisites

- Linear array traversal.
- Prefix minimum concepts (identical to single-transaction stock profit).
