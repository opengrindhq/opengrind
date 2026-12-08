Given a list `nums` of `n` pairs. Each pair is `[category, val]`. The category is 0, 1 or 2, and `val` is an integer.

A subarray (a run of pairs next to each other) is balanced when it has the same number of pairs of each category, and no `val` appears twice in it.

Return the length of the longest balanced subarray, or 0 if there is none.

## Constraints

- `1 <= nums.length <= 10^5`
- `nums[i].length == 2`
- `0 <= nums[i][0] <= 2`
- `0 <= nums[i][1] <= 10^9`
