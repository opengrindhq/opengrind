You are given a list of whole numbers, `nums`. Put its values back in any order you like, using each one exactly once. Call the new list `perm`.

A position `i` is a win when `perm[i]` is strictly greater than `nums[i]`. Equal values are not a win.

<figure data-figure="question"></figure>

Return the largest number of wins you can get. This is called the greatness of `nums`. Values may repeat, and the answer can be `0`.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
