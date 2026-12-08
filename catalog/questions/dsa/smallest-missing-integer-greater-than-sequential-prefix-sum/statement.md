You get a list `nums` of positive integers. Start at the first number and read to the right, and stop at the first number that is not exactly one more than the number before it. The numbers read this way form a stretch. The first number alone always counts as a stretch, even if nothing else follows it. Call the sum of that stretch `T`.

Return the smallest integer `x` that is at least `T` and does not appear in `nums`.

## Constraints

- `1 <= nums.length <= 50`
- `1 <= nums[i] <= 50`
