A conveyor belt holds packages in one fixed line. Package `i` weighs `weights[i]`.

A ship takes packages from the front of the line, in order, and cannot skip one. Each day it loads packages until the next one would push its total weight above the ship's capacity, then it sails. Every package must be shipped, and the ship cannot carry a package heavier than its capacity.

Return the smallest capacity that ships every package within `days` days.

## Constraints

- `1 <= days <= weights.length <= 5 * 10^4`
- `1 <= weights[i] <= 500`
