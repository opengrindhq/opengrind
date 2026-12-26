A village has `n` houses, numbered 1 to `n`, and every house needs water. A house can get it in two ways:

- **From its own well.** Digging a well at house `i` costs `wells[i - 1]`.
- **Through pipes,** from a house that has a well. Water can pass through other houses on the way.

Each entry of `pipes` is `[house1, house2, cost]`: a pipe you may build between two houses. Water can flow through it in either direction. The same two houses may appear in several entries, with different costs.

Return the smallest total cost of wells and pipes that gives every house water.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10000`, and `wells` has length `n`
- `0 <= wells[i] <= 100000`
- `1 <= pipes.length <= 10000`
- Each pipe has 3 values, with `1 <= house1, house2 <= n` and `house1 != house2`
- `0 <= cost <= 100000`
