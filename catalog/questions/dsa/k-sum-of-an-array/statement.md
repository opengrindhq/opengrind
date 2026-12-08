You get a list of integers, `nums`, and a positive integer `k`. A subsequence is made by keeping some entries of `nums`, in their original order, and dropping the rest. Keeping no entries gives the empty subsequence, whose sum is 0.

Find the sum of every subsequence, list all of those sums from largest to smallest, keeping repeats, and return the `k`th value in that list.

Two subsequences that keep different positions count as different, even when their sums are equal.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
- `1 <= k <= min(2000, 2^nums.length)`
