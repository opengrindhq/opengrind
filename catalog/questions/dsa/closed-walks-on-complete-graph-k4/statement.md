Four vertices are named O, X, Y and Z. Every pair of them is joined by an edge, so from any vertex you can move to any of the other three.

<figure data-figure="question"></figure>

A walk starts at O and makes exactly `n` steps. Each step moves along one edge to a different vertex. Count the walks that are back at O after the last step. Two walks are different when their sequences of visited vertices differ.

Return that count modulo 1000000007.

## Constraints

- `1 <= n <= 10000`
