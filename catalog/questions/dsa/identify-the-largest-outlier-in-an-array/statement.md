You are given an integer array `nums` of length `n`. Exactly `n - 2` of its elements are special numbers. One of the two remaining elements equals the sum of the special numbers. The last element is an outlier: it is neither a special number nor the element that holds the sum.

The special numbers, the sum element and the outlier each sit at their own index, though some of them may share a value.

Return the largest value that could be the outlier. The input always has at least one possible outlier.

## Constraints

- `3 <= nums.length <= 10^5`
- `-10^3 <= nums[i] <= 10^3`
