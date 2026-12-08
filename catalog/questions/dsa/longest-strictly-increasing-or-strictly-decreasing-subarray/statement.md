You are given a list of whole numbers. Look for a stretch of neighbouring entries, with no gaps, where each entry is larger than the one before it all the way through. Look also for a stretch where each entry is smaller than the one before it all the way through. Call the first kind a steady climb and the second kind a steady drop. A single entry counts as a steady stretch of length one.

Return the number of entries in the longest steady climb or steady drop.

## Constraints

- `1 <= nums.length <= 50`
- `1 <= nums[i] <= 50`
