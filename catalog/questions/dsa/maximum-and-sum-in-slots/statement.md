You are given a list of integers `nums` and an integer `num_slots`. There are `num_slots` slots, numbered from 1 to `num_slots`.

Place every number of `nums` into a slot. Each slot holds at most two numbers, and a slot may stay empty.

A number scores the bitwise AND of itself and the number of its slot. For example, 7 in slot 2 scores `7 AND 2 = 2`.

Return the largest total score of all the numbers.

<figure data-figure="question"></figure>

## Constraints

- `n == nums.length`
- `1 <= num_slots <= 9`
- `1 <= n <= 2 * num_slots`, so there is always room for every number
- `1 <= nums[i] <= 15`, and values may repeat
