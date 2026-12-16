You have a list of whole numbers, `nums`. You start at the first position. The value at a position is the longest jump you may make from it: from position `i` you can move forward to any position from `i + 1` to `i + nums[i]`, inclusive. A value of 0 means no forward move from there.

Return whether some sequence of jumps takes you to the last position.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^4`
- `0 <= nums[i] <= 10^5`
