You have a list `nums` of `n` integers and a list `multipliers` of `m` integers, where `m <= n`.

You take exactly `m` turns. On turn `i` (counting from 0), take one value from the front or the back of `nums`, multiply it by `multipliers[i]`, and add the product to your score. That value is then removed from `nums`.

Return the largest score you can reach after all `m` turns.

## Constraints

- `1 <= m <= 300`
- `m <= n <= 10^5`
- `-1000 <= nums[i], multipliers[i] <= 1000`
