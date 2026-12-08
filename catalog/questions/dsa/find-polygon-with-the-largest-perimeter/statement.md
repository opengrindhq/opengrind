A polygon is a closed geometric shape with at least three straight sides. A set of `k >= 3` side lengths can form a valid polygon if and only if its longest side is strictly shorter than the sum of all the other sides combined.

Given a list of positive integers `nums`, choose three or more lengths from `nums` that can form a polygon such that the sum of their lengths is as large as possible.

Return the maximum perimeter of such a polygon, or `-1` if no valid polygon can be formed.

## Constraints

- `3 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
