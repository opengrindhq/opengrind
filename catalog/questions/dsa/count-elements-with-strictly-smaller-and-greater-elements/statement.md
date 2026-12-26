You are given a list of integers, `nums`. An entry counts when both of these hold:

- some value in the list is strictly smaller than it
- some value in the list is strictly greater than it

The two values can be anywhere in the list. Entries with the same value are counted separately.

Return how many entries count, or 0 if none do.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 100`
- `-10^5 <= nums[i] <= 10^5`
