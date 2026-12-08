## Walk outwards from every node

Every path has a first node. So try each node as a start, and from it walk every valid path that goes outwards, never turning back along an edge already used. Keep the longest valid path seen.

This is correct, because the tree has no cycles and each path is found from its start. But it walks the same stretches again and again from different starts, so it is O(n²) in time. At 100,000 nodes it is far too slow.

## Bottom-up chains, combine the two best children

Root the tree at node 0 and process the nodes children first. Every node is handled after all of its children.

For a node `v`, let `down[v]` be the longest valid chain that starts at `v` and goes down. A child `c` can extend that chain only if its letter differs from `v`, so `down[v]` is one more than the best such `down[c]`, or just 1 when no child qualifies.

A longest path has a highest node. From that node the path goes one valid chain down on each side. So at `v`, take the two best valid child chains, `first` and `second`, and the candidate path through `v` has `first + second + 1` nodes. Keep the best candidate over all nodes.

The order is a breadth-first list from the root, read backwards. This avoids recursion, which would run out of stack on a single long line of 100,000 nodes. Each node and each edge is looked at once, so the time is O(n) and the space is O(n).

Walk through the first example, with `parent = [-1, 0, 1, 1, 3]` and `s = "qqrsq"`. The reverse breadth-first order is 4, 3, 2, 1, 0. Node 4 has `down = 1`. Node 3 (letter s) has child 4 (letter q), so `down[3] = 2` and the candidate is 2. Node 2 has `down = 1`. Node 1 (letter q) has children 2 (r) and 3 (s), both different, with chains 1 and 2. So the best two are 2 and 1, the candidate is `2 + 1 + 1 = 4`, and `down[1] = 3`. Node 0 has child 1 with the same letter q, so it adds nothing. The answer is 4.
