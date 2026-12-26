You have two integers, `num` and `t`. An integer `x` is reachable if you can make `x` and `num` equal using at most `t` moves.

In one move, you change `x` by 1 and `num` by 1 at the same time. Each of them goes up or down, and you choose the two directions separately.

Return the largest reachable `x`, meaning its value before any move. During the moves, `x` and `num` may be any integers, including ones above 50 or below 1.

<figure data-figure="question"></figure>

## Constraints

- `1 <= num <= 50`
- `1 <= t <= 50`
