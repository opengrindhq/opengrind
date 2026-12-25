You get a list of integers `nums` and a number `k`. Pick exactly `k` of the values and keep them in their original order. A value that appears more than once can be picked each time it appears.

To compare two lists of `k` values, find the first place where they differ. The list with the smaller value there is the **more competitive** one.

Return the most competitive list you can build.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
- `1 <= k <= nums.length`
