An array of integers `nums` contains `n` elements, indexed starting from 0.

For each index `i` from `0` to `n - 1`, partition the array into two segments:
1. The prefix containing the first `i + 1` elements: `nums[0], ..., nums[i]`.
2. The suffix containing the remaining `n - i - 1` elements: `nums[i + 1], ..., nums[n - 1]`.

The discrepancy at index `i` is defined as the absolute gap between the floor-divided mean of the prefix and the floor-divided mean of the suffix. Both means discard fractional parts via integer division. If either segment has 0 elements, treat its mean as 0.

Return the index that produces the smallest discrepancy. When several indices achieve the same minimum, pick the lowest index.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^5`
