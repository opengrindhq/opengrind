You are given a list of whole numbers `nums` and two numbers `min_k` and `max_k`.

Call a contiguous piece of `nums` a fixed-bound run when its smallest value is exactly `min_k` and its largest value is exactly `max_k`. Two runs are different when they cover different positions, even if they hold the same values.

Return how many fixed-bound runs there are. The two numbers can come in either order; if `min_k` is bigger than `max_k`, no run can qualify.

## Constraints

- `2 <= nums.length <= 10^5`
- `1 <= nums[i], min_k, max_k <= 10^6`
