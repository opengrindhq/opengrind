A row of `n` marbles has weights `weights[0]` through `weights[n-1]`. Split the row into exactly `k` non-empty pieces. Each piece is a run of neighbouring marbles, and every marble belongs to exactly one piece.

A piece that runs from marble `i` to marble `j`, inclusive, costs `weights[i] + weights[j]`. A piece made of a single marble costs twice that marble's weight. The score of a split is the total cost of its pieces.

Return the gap between the highest score and the lowest score that any valid split can have.

## Constraints

- `1 <= k <= weights.length <= 10^5`
- `1 <= weights[i] <= 10^9`
