Someone had an array `arr` of positive integers and a positive integer `k`. They wrote down two new lists, each as long as `arr`:

- `lower`: every entry of `arr` minus `k`.
- `higher`: every entry of `arr` plus `k`.

Then `arr`, `k` and the two lists were lost. Only the numbers of the two lists survived, mixed together in one array `nums`. Nothing says which list a number came from.

<figure data-figure="question"></figure>

Given `nums`, return an array `arr` that could have produced it, in any order. A number can appear more than once. If more than one `arr` fits, return any of them. Every input has at least one.

## Constraints

- `2 * n == nums.length`
- `1 <= n <= 1000`
- `1 <= nums[i] <= 10^9`
