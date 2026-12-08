You get an array `nums` of length `n` and an odd number `k`. Choose exactly `k` subarrays of `nums`. A subarray is a non-empty run of neighbouring elements. The chosen subarrays must not overlap, though two of them may touch, with one ending right where the next begins.

Number the chosen subarrays from 1 to `k`, in order from left to right. Let `sum_j` be the sum of the elements of subarray `j`. The strength of the choice is the total of `sum_j * (k - j + 1)` over all `j` from 1 to `k`, where the terms for odd `j` are added and the terms for even `j` are subtracted.

Return the largest strength you can reach.

## Constraints

- `1 <= n <= 10^4`, where `n` is the length of `nums`
- `-10^9 <= nums[i] <= 10^9`
- `1 <= k <= n`
- `1 <= n * k <= 10^6`
- `k` is odd
