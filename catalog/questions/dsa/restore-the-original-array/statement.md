Someone started with an array `arr` of positive integers and picked a positive integer `k`. From it they wrote two lists: `lower`, where each entry is an entry of `arr` minus `k`, and `higher`, where each entry is an entry of `arr` plus `k`. Both lists have the same length as `arr`.

Then the lists and `arr` were lost. Only the numbers survived, all of them together in one array `nums`, with no record of which list each number came from.

Return an array `arr` that could have produced `nums` this way. If more than one array works, return any of them. Every input has at least one such array.

## Constraints

- `2 * n == nums.length`
- `1 <= n <= 1000`
- `1 <= nums[i] <= 10^9`
