You get a list `nums` of three whole numbers, one for each side of a shape. Decide what the three sides make.

Three lengths make a triangle only when, for each side, the other two sides together are longer than that side.

Return one of these strings:

- `"equilateral"` when all three sides are the same length.
- `"isosceles"` when exactly two sides are the same length.
- `"scalene"` when all three sides are different lengths.
- `"none"` when the three lengths cannot make a triangle.

## Constraints

- `nums.length == 3`
- `1 <= nums[i] <= 100`
