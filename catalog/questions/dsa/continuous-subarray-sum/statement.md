Here is a list of whole numbers called `nums`, along with a divisor `k`. Decide whether the list has a run of neighbouring values that is long enough and whose sum is a multiple of `k`.

A good run has at least two values, and its sum is a multiple of `k`. Zero is a multiple of every `k`.

Return `true` if such a run exists, and `false` otherwise.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
- `0 <= sum(nums) <= 2^31 - 1`
- `1 <= k <= 2^31 - 1`
