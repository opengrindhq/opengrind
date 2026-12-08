You get an array `nums` of positive integers. Cut it into one or more pieces. Each piece is a run of neighbouring elements, every element lands in exactly one piece, and the pieces follow the array's order.

Call a way of cutting the array good when no value shows up in two different pieces. A value can appear many times inside one piece.

Return how many good ways there are to cut `nums`. The answer can be large, so return it modulo `1000000007`.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
