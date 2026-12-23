You are given a list of integers `nums`, none of them negative, and two lengths, `first_len` and `second_len`.

Choose two subarrays: one of length `first_len` and one of length `second_len`. A subarray is a run of consecutive elements. The two must not share any position, but they may sit side by side. Either one may come first.

<figure data-figure="question"></figure>

Return the largest total of the elements in the two subarrays.

## Constraints

- `1 <= first_len, second_len <= 1000`
- `2 <= first_len + second_len <= 1000`
- `first_len + second_len <= nums.length <= 1000`
- `0 <= nums[i] <= 1000`
