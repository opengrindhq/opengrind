You are given an array `nums` of n positive integers, and an array `removeQueries` that lists every index of `nums` exactly once, in some order.

Remove the numbers one at a time. Query `i` removes the number at index `removeQueries[i]`. It leaves a gap: the other numbers keep their places.

A **segment** is a longest possible stretch of neighbouring numbers that are all still there, with no gap inside. Its sum is the total of its numbers.

<figure data-figure="question"></figure>

Return an array `answer` of length n, where `answer[i]` is the largest sum of any segment after queries `0` to `i`. When no numbers are left, the largest sum is 0.

## Constraints

- `n == nums.length == removeQueries.length`
- `1 <= n <= 10^5`
- `1 <= nums[i] <= 10^9`
- `0 <= removeQueries[i] < n`
- All values in `removeQueries` are different.
