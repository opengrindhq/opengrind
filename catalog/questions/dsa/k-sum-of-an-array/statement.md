You get a list of integers, `nums`, and a positive integer `k`. A subsequence keeps some of the numbers in `nums`, in their original order, and leaves out the rest. It may keep all of them. It may also keep none: that is the empty subsequence, and its sum is 0.

List the sums of all subsequences from largest to smallest, and return the `k`th sum in that list.

<figure data-figure="question"></figure>

Two subsequences that keep different positions both count, even when their sums are equal. So the same sum can appear more than once.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
- `1 <= k <= min(2000, 2^nums.length)`
