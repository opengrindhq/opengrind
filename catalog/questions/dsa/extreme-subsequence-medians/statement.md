You are given a list `nums` of integers and an integer `k`.

Choose any `k` of the numbers and keep them in their original order to form a subsequence of length `k`. The order does not change the median, so only the chosen values matter.

To find the median, sort the chosen values. For odd `k`, the median is the value at position `(k + 1) / 2` (counting from 1). For even `k`, it is the value at position `k / 2` (counting from 1), the lower of the two middle values.

Return a list `[largest, smallest]`: the largest median any such subsequence can have, followed by the smallest median any such subsequence can have.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= k <= nums.length`
- `-10^9 <= nums[i] <= 10^9`
