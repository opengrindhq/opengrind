There are `n` nodes, numbered `0` to `n - 1`. You are given `edges`, a list of one-way links between them. Each `[a, b]` is a link from node `a` to node `b`.

Choose some nodes to start from. You reach every node you start from, and every node you can get to by following links from one of them.

Return the smallest set of starting nodes that reaches all `n` nodes. There is always exactly one smallest set. You may return its nodes in any order.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^5`
- `1 <= edges.length <= 10^5`
- `edges[i].length == 2`
- `0 <= a, b < n` for every link `[a, b]`
- No link appears twice.
- The links never form a loop: following them never brings you back to a node you left.
