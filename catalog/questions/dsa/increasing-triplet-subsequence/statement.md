You get a list of integers. Decide whether the list holds three values that rise strictly. That means three positions, in order from left to right, where the first value is less than the second, and the second is less than the third.

Return `true` if such a set of three exists, and `false` if it does not.

Equal values never count as rising. The three positions must be different, but they don't need to sit next to each other. Aim for linear time and constant extra space.

## Constraints

- `1 <= nums.length <= 5 * 10^5`
- `-2^31 <= nums[i] <= 2^31 - 1`
