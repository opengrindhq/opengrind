## Pattern

Prefix and suffix sum accumulation with a running single-pass variable.

## Key insight

Instead of recalculating prefix and suffix sums at each split point, accumulate a single running prefix sum. Suffix sums are obtained immediately by subtracting the running prefix sum from the precomputed total sum, allowing `O(1)` evaluation per index.

## Questions that lead there

1. How does the prefix sum at index `i` relate to the prefix sum at index `i - 1`?
2. If you know the sum of all elements, how can you find the sum of elements from index `i + 1` to `n - 1` in `O(1)` time?
3. What happens at index `n - 1` when the right-hand segment contains 0 elements?
4. What division operator is required by "rounded down"?
5. When multiple split points yield the identical minimum difference, which one should be kept?

## Traps

- **Excluding the final index.** Stopping the loop at index `n - 2` to avoid division by zero ignores the valid case where index `n - 1` produces the minimum difference. Let them run `two-elements-last-wins`.
- **Using float rounding instead of integer floor.** Rounding to the nearest integer instead of down changes the averages and can pick a different index. Let them run `trap-floor-division`.
- **Letting a later tie replace an earlier one.** Updating the best index on `<=` returns the last of several equal differences, but the statement asks for the lowest. Let them run `tie-break-earliest`.

## Prerequisites

- Prefix sums and running accumulation.
- Integer floor division semantics.
- 64-bit integer overflow awareness.
