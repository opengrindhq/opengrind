You get an integer array `nums`.

Look at every run of three neighbouring values. Runs may overlap. A run counts when its first and third values add up to exactly half of its middle value. Half of an odd number is not an integer, so a run with an odd middle value never counts.

Return how many runs count. If none do, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `3 <= nums.length <= 100`
- `-100 <= nums[i] <= 100`
