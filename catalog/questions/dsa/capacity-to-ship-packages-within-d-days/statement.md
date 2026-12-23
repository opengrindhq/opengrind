Packages stand in a line, in a fixed order. Package `i` weighs `weights[i]`.

One ship carries them, one trip a day. Each day it takes packages from the front of the line, in order. It can't skip a package or split one. The day's total weight can't be more than the ship's capacity.

<figure data-figure="question"></figure>

Return the smallest capacity that ships every package within `days` days. Using fewer days is fine.

## Constraints

- `1 <= days <= weights.length <= 5 * 10^4`
- `1 <= weights[i] <= 500`
