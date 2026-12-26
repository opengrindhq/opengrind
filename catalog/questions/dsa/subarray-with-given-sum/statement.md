You get a list of integers `nums` and an integer `target`. A run is one or more values that sit next to each other in the list. Find a run whose values add up to exactly `target`.

Return its first and last positions as `[start, end]`, counting from 0. If several runs work, return any one of them. If no run works, return `[-1, -1]`.

Both the values and `target` can be negative.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
- `-10^14 <= target <= 10^14`
