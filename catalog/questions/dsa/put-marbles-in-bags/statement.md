A row of `n` marbles has weights `weights[0]` through `weights[n-1]`. Split the row into exactly `k` pieces. Each piece is one or more neighbouring marbles, and every marble belongs to exactly one piece.

A piece that runs from marble `i` to marble `j` costs `weights[i] + weights[j]`. A piece of a single marble costs twice its weight. The score of a split is the total cost of its pieces.

<figure data-figure="question"></figure>

Return the highest score any split can have minus the lowest. If only one split is possible, return 0.

## Constraints

- `1 <= k <= weights.length <= 10^5`
- `1 <= weights[i] <= 10^9`
