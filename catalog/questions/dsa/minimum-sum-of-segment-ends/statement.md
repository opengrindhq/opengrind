You get two arrays, `nums` and `targets`. Cut `nums` into exactly as many pieces as `targets` has values. The pieces are runs of neighbouring numbers, they go in order, they do not overlap, and together they use every number.

The piece at position `t`, counting from the left starting at 0, must have a bitwise AND of its numbers equal to `targets[t]`. A piece is worth its last number.

Return the least total worth of the pieces. If no cut works, return -1.

## Constraints

- `1 <= nums.length <= 10^4`
- `1 <= targets.length <= min(nums.length, 10)`
- `1 <= nums[i] < 10^5`
- `0 <= targets[j] < 10^5`
