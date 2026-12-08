You are given a target string and a list of parts. Each part is a string with a cost. You may place any part on the target as many times as you like, and every placement costs that part's price.

A placement is valid only where the part matches the target exactly. Placed parts may overlap, and they may touch, but together they must cover every character of the target. Parts that never match the target are simply unusable, and so are parts longer than the target.

Return the least total cost of placements that covers the whole target. If no set of placements covers it, return -1.

## Constraints

- `1 <= len(target) <= 2000`
- `1 <= len(parts) == len(costs) <= 50`
- `1 <= len(parts[i]) <= 20`
- `0 <= costs[i] <= 10^4`
