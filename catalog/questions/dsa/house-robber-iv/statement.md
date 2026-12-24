Houses stand in a row. House `i` holds `nums[i]` dollars, counting from 0.

A robber takes all the money from each house they rob. They must rob at least `k` houses, and never two that stand next to each other.

<figure data-figure="question"></figure>

The robber's capability is the largest amount taken from any one house. Return the smallest capability that still lets the robber rob at least `k` houses.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `1 <= k <= (nums.length + 1) / 2`
