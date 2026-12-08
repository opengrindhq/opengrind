Given a list `nums` and the numbers `k`, `op1` and `op2`, you may change its entries with two kinds of move.

Move A, halving: take one position and set its entry to the ceiling of half of it. Use this at most `op1` times overall, and no more than once on any single position.

Move B, taking away: take one position whose entry is at least `k`, and lower that entry by `k`. Use this at most `op2` times overall, and no more than once on any single position.

One position may receive both moves, but each kind only once there. If it receives both, you decide which goes first. A taking-away step needs the entry to be at least `k` at the moment it happens.

Report the least total the entries can reach after any sequence of these moves, the empty sequence included.

## Constraints

- `1 <= nums.length <= 100`
- `0 <= nums[i] <= 10^5`
- `0 <= k <= 10^5`
- `0 <= op1, op2 <= nums.length`
