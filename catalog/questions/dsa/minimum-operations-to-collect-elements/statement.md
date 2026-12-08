Your input is a list `nums` of positive whole numbers, plus a number `k`. Values can repeat.

Each move takes the final entry of `nums` and places it in a collection. Once taken, an entry leaves the list, so every move works on the new last entry.

Return the fewest operations needed until your collection holds every value from 1 to `k`.

The input is always built so that every value from 1 to `k` appears in `nums`.

## Constraints

- `1 <= nums.length <= 50`
- `1 <= nums[i] <= nums.length`
- `1 <= k <= nums.length`
