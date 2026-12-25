You have a list of side lengths, `nums`. Each number is one side, and lengths may repeat.

Choose three or more of the sides. They form a polygon when the longest one is strictly shorter than all the other chosen sides added together. If the others only match it, the shape is flat and doesn't count.

<figure data-figure="question"></figure>

Return the largest perimeter of a polygon you can make. The perimeter is the sum of the chosen sides. If no choice forms a polygon, return `-1`.

## Constraints

- `3 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
