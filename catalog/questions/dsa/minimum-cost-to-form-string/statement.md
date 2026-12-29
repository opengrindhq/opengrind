You are given a string `target` and a list of `parts`. Using part `parts[i]` once costs `costs[i]`.

You can place a part on the target wherever its letters match the target's letters exactly. A part must lie fully inside the target. You can place the same part as many times as you like, and you pay its cost each time.

Placed parts may overlap or touch. Together they must cover every letter of the target.

<figure data-figure="question"></figure>

Return the least total cost of placements that cover the whole target. If no set of placements covers it, return `-1`.

The same part can appear in the list twice, with different costs.

## Constraints

- `1 <= len(target) <= 2000`
- `1 <= len(parts) == len(costs) <= 50`
- `1 <= len(parts[i]) <= 20`
- `0 <= costs[i] <= 10^4`
- All strings use lowercase English letters.
