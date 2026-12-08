A village has `n` houses, numbered 1 to `n`, and every house needs water. There are two ways to give a house water:

- Dig a well in it. Digging in house `i` costs `wells[i - 1]`.
- Run a pipe to it from a house that already has water. Water can pass along a chain of pipes, so a house may be served through several others.

Each pipe is written `[house1, house2, cost]`. It can carry water in either direction for `cost`. Two houses may be linked by several pipes at different prices.

Find the cheapest total price that gets water to every house.

## Constraints

- `2 <= n <= 10000`, and `wells` has length `n`
- `0 <= wells[i] <= 100000`
- `1 <= pipes.length <= 10000`
- Each pipe has 3 values, and `1 <= house1, house2 <= n` with `house1 != house2`
- `0 <= cost <= 100000`
