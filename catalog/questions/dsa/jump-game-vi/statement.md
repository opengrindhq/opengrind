You stand on the first of a row of `n` numbers, at position 0. In one move you may step forward to any later position, as long as it is at most `k` places ahead and still on the row. Every position you land on adds its number to your score, the starting position included.

Return the largest score you can get by walking from the first position to the last.

## Constraints

- `1 <= nums.length, k <= 10^5`
- `-10^4 <= nums[i] <= 10^4`
