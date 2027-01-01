There are `n` nodes on a straight line. Node `i` sits at position `positions[i]`. The positions come in any order, and two nodes may share one.

Two nodes are linked when the distance between them is at most `threshold`. Two nodes are **connected** when you can get from one to the other along links, through as many other nodes as you like. Every node is connected to itself.

You are also given `queries`. Each query is a pair of node numbers `[a, b]`. Return a list with one answer per query, in the same order: true if nodes `a` and `b` are connected, and false if not.

<figure data-figure="question"></figure>

## Constraints

- `2 <= positions.length <= 10^5`
- `0 <= positions[i] <= 10^9`
- `0 <= threshold <= 10^9`
- `1 <= queries.length <= 10^5`
- Each query has two elements, `a` and `b`, with `0 <= a, b < positions.length`
