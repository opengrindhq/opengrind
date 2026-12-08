## Search over (node, next color) pairs

Where a walk can go next depends on the color it needs next, not only on the node it stands on. So each node becomes two states: "the next edge must be red" and "the next edge must be blue". Node 0 starts in both states, at distance 0.

From a state, follow only the edges of the color it expects. Each such edge leads to the other state of the node it reaches, one edge further along. Search the states in order of distance. The first time a state is reached is the shortest walk into that state. The answer for a node is the smaller of its two distances, or `-1` if neither state is reached.

On the first example, `n = 4`, red edges `0→1` and `2→3`, blue edge `1→2`:

| Step | State taken | Edge followed | New state reached |
|---|---|---|---|
| 0 | node 0, red next | red 0→1 | node 1, blue next, distance 1 |
| 1 | node 1, blue next | blue 1→2 | node 2, red next, distance 2 |
| 2 | node 2, red next | red 2→3 | node 3, blue next, distance 3 |

The answers are 0, 1, 2 and 3, so the result is `[0, 1, 2, 3]`.

There are at most `2n` states, and each one is taken once and looks at its own edges once. The search takes O(n + E) time and O(n + E) space, where E is the number of edges.
