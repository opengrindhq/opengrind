You are given a list `nums` of integers and an integer `k`.

Choose any `k` of the numbers and keep them in their original order. This is a subsequence of length `k`. The numbers you choose don't have to be next to each other.

To find its median, sort the chosen numbers. For odd `k`, the median is the middle one. For even `k`, two numbers are in the middle, and the median is the lower of the two. Counting from 1, that is position `(k + 1) / 2` for odd `k` and `k / 2` for even `k`.

<figure data-figure="question"></figure>

Return a list `[largest, smallest]`: the largest median any such subsequence can have, then the smallest. Values may repeat, and the two answers may be equal.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= k <= nums.length`
- `-10^9 <= nums[i] <= 10^9`
