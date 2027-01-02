You get an array of integers `nums` and an odd number `k`. Choose exactly `k` subarrays of `nums`. A subarray is a non-empty run of neighbouring elements.

The chosen subarrays must not overlap. They may touch: one can start right after another ends. Elements between them may be left out.

Number the chosen subarrays from left to right, 1 to `k`. Each sum is multiplied by a weight that depends only on its number:

- The first sum is multiplied by `k`, the second by `k - 1`, and so on, down to 1 for the last.
- The results for subarrays 1, 3, 5 and so on are added. The results for subarrays 2, 4, 6 and so on are subtracted.

For `k = 3`, the strength is `3 * sum1 - 2 * sum2 + 1 * sum3`.

<figure data-figure="question"></figure>

Return the largest strength you can reach. It can be negative, and it may not fit in 32 bits.

## Constraints

- `1 <= n <= 10^4`, where `n` is the length of `nums`
- `-10^9 <= nums[i] <= 10^9`
- `1 <= k <= n`
- `1 <= n * k <= 10^6`
- `k` is odd
