You are given an integer array `nums`. Treat it as a circle: after the last position comes position 0, and before position 0 comes the last position.

Build a new array `result` of the same length. Each position `i` makes its own move:

- If `nums[i]` is positive, start at `i` and move `nums[i]` steps to the right.
- If `nums[i]` is negative, start at `i` and move `-nums[i]` steps to the left.
- If `nums[i]` is zero, stay at `i`.

Then `result[i]` is the value of `nums` at the position where the move stops. A zero therefore gives `0`.

<figure data-figure="question"></figure>

A move may go around the circle more than once. Moves never change `nums`, so every position uses the values as given.

Return `result`.

## Constraints

- `1 <= nums.length <= 100`
- `-100 <= nums[i] <= 100`
