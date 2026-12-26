You are given a doubly linked list of integers, starting at `head`. The values are distinct, and they increase from `head` to the last node. Each node has a `val`, a `prev` link to the node before it, and a `next` link to the node after it. The `child` link is always empty.

You are also given a target `x`. Count the triplets of nodes whose values add up to `x`. A triplet is three different nodes. Its order does not matter, so each set of three nodes counts once.

<figure data-figure="question"></figure>

Return the number of such triplets. If there are none, or the list has fewer than three nodes, return 0.

## Constraints

- `1 <= number of nodes <= 1000`
- `-10^5 <= val <= 10^5` for every node
- `-3 * 10^5 <= x <= 3 * 10^5`
