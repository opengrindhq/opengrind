You have `num_slots` slots, numbered from 1 to `num_slots`. Each slot can hold at most two numbers. You must place every number of `nums` into a slot. A slot does not have to be filled.

The score of one number is its bitwise AND with the number of the slot it is placed in. The score of a placement is the sum of the scores of all its numbers.

Return the largest score possible.

## Constraints

- `n == nums.length`
- `1 <= num_slots <= 9`
- `1 <= n <= 2 * num_slots`
- `1 <= nums[i] <= 15`
