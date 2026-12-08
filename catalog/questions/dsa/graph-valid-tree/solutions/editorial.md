## Search from every node

A tree on `n` nodes has exactly `n - 1` edges, and it connects every node. Check the edge count first. If it is right, pick each node in turn as a start, and search the graph from it. If every search reaches all `n` nodes, the graph is a tree.

This is correct. But the searches repeat the same work from every start. Each one costs O(n + m) time, so the total is O(n * (n + m)), and with 2,000 nodes and up to 5,000 edges that is too slow.

## Union-find

Give every node its own group, with a root that names the group. Read the edges one at a time. For each edge, find the root of each end. If the roots match, the two nodes were already connected, so this edge closes a loop, and the answer is `false`. If they differ, join the two groups.

After the edge count check, a graph with no loops and `n - 1` edges has exactly one group, so it is a tree. Finding a root follows parent links, and path halving shortens them as it goes, so each step is close to constant time.

On the first example, `n = 5` and `edges = [[0, 1], [0, 2], [0, 3], [1, 4]]`. Each node starts as its own root. Edge `0 1` joins 0 into 1. Edge `0 2` finds the root of 0 is 1, then joins 1 into 2. Edge `0 3` joins the root 2 into 3. Edge `1 4` finds the root of 1 is 3, then joins 3 into 4. No edge found two ends already in one group, and there are four edges, so the answer is `true`.

This takes close to O(n + m) time and O(n) space.
