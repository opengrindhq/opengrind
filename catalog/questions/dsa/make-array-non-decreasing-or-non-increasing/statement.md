You are given an array of integers, `nums`. In one move you pick a position and add 1 to its value or subtract 1 from it.

Return the fewest moves that make the array go one way only. That means one of these holds:

- **Non-decreasing:** no value is smaller than the one before it.
- **Non-increasing:** no value is larger than the one before it.

Equal neighbours are fine either way. The order of the positions never changes, and values may become negative.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^4 <= nums[i] <= 10^4`
