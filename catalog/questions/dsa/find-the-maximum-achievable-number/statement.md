You have two whole numbers, `num` and `t`. A number `x` is reachable if you can make `x` equal to the current `num` using at most `t` moves.

In one move, you change `x` by 1 and `num` by 1 at the same time. Each one can go up or down, so the pair can move in either direction, as long as it is one step each.

Return the largest reachable `x`. During the moves, `x` and `num` may be any whole numbers, including ones above 50 or below 1.

## Constraints

- `1 <= num <= 50`
- `1 <= t <= 50`
