Each hero has a strength, and `nums[i]` is the strength of hero `i`. A group is any non-empty set of heroes. Heroes are told apart by their position, so two heroes with the same strength are still two different heroes.

The power of a group is the square of the strength of its strongest hero, multiplied by the strength of its weakest hero.

Return the sum of the powers of every non-empty group, taken modulo `10^9 + 7`.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
