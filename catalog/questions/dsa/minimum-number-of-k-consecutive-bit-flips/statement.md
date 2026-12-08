You have a list of bits, `nums`, and a window size `k`. In a single move, choose any block of `k` consecutive bits and toggle each bit (0 becomes 1, and 1 becomes 0).

Find the fewest moves needed to transform every entry into 1. If reaching a state with no zeros is unreachable, return `-1`.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= k <= nums.length`
- Each entry in `nums` is `0` or `1`.
