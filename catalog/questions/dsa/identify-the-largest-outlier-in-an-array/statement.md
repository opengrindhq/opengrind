You are given an integer array `nums` of length `n`. Exactly `n - 2` of its elements are special numbers. One other element, the sum element, equals the sum of the special numbers. The one left over is the outlier. The elements are in any order, and nothing marks which element is which.

The special numbers, the sum element and the outlier each sit at their own index, but they may share a value.

Return the largest value that could be the outlier. The input always has at least one possible outlier.

<figure data-figure="question"></figure>

## Constraints

- `3 <= nums.length <= 10^5`
- `-10^3 <= nums[i] <= 10^3`
