You are given an array of integers `distance`. Start at the origin of a grid and walk a path made of straight legs. The first leg goes north for `distance[0]` units, the next goes west for `distance[1]` units, then south for `distance[2]`, then east for `distance[3]`. After each leg the direction turns counter-clockwise, and the four directions repeat in that order.

Return `true` if the path ever touches or crosses a point it has already walked through, including its starting point. Otherwise return `false`.

## Constraints

- `1 <= distance.length <= 10^5`
- `1 <= distance[i] <= 10^5`
