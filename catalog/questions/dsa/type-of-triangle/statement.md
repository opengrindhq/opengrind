You get a list `nums` of three whole numbers, the lengths of three sides. They can come in any order. Decide what kind of triangle the sides make, if they make one.

Three sides make a triangle only when each side is shorter than the other two added together.

<figure data-figure="question"></figure>

Return one of these strings:

- `"equilateral"` when they make a triangle and all three sides are equal.
- `"isosceles"` when they make a triangle and exactly two sides are equal.
- `"scalene"` when they make a triangle and all three sides are different.
- `"none"` when they can't make a triangle.

## Constraints

- `nums.length == 3`
- `1 <= nums[i] <= 100`
