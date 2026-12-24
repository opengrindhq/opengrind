A network has `n` nodes numbered from `0` to `n - 1`. Some pairs of nodes are joined by a link. A link joins its two nodes in both directions. The link from `edges[i] = [a, b]` succeeds with probability `succ_prob[i]`, and each link succeeds or fails independently of the others.

A route is a sequence of links that joins two nodes. Its chance of success is the product of the success probabilities of its links.

Given a start node and an end node, find the route between them with the highest chance of success, and return that chance.

If the end node cannot be reached from the start node, return `0`. An answer within `1e-5` of the true value is accepted.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^4`
- `0 <= start_node, end_node < n`, and `start_node != end_node`
- `0 <= a, b < n` and `a != b` for every link `[a, b]`
- `0 <= len(succ_prob) == len(edges) <= 2 * 10^4`
- `0 <= succ_prob[i] <= 1`
- There is at most one link between every two nodes.
