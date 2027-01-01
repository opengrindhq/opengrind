You have a list of integers `nums`, in any order, and a target `k`. Values may repeat. One operation deletes the smallest value in `nums`. When several copies share the smallest value, it deletes just one of them.

<figure data-figure="question"></figure>

Return the fewest operations needed so that every value left in `nums` is at least `k`. If that is already true, return `0`.

## Constraints

- `1 <= nums.length <= 50`
- `1 <= nums[i] <= 10^9`
- `1 <= k <= 10^9`
- At least one value in `nums` is at least `k`.
