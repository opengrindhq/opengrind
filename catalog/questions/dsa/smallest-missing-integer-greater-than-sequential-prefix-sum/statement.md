You get a list `nums` of positive integers, in any order. Numbers can repeat.

The **stretch** starts at the first number. It goes on to the right while each number is exactly one more than the number before it, and it ends before the first number that isn't. The first number alone counts as a stretch.

Let `T` be the sum of the stretch. Return the smallest integer that is at least `T` and does not appear anywhere in `nums`. The answer can be `T` itself.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 50`
- `1 <= nums[i] <= 50`
