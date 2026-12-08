## Reach from every vertex

Find every vertex each vertex can reach, by a walk along the edges from each one. Two vertices are in the same component when each reaches the other. Count the groups as you go. Each walk costs O(V + E), and there are V of them, so the total is O(V * (V + E)) time. The reach table takes O(V^2) space. That is fine for a few hundred vertices and too slow at 5,000.

## Tarjan's walk with a stack

Walk the graph with a depth-first search. Give each vertex an entry number, the order it is first reached. Keep a stack of vertices that have been reached but not yet placed in a group. For each vertex, keep `low`: the smallest entry number it can reach while staying on the stack.

When a vertex finishes with `low` equal to its own entry number, nothing above it can get back earlier. Pop the stack down to that vertex. Those vertices form one component, and the count goes up by one.

Each vertex and edge is handled a fixed number of times, so the time is O(V + E). The stack and the entry data take O(V + E) space.

Take the first example, `n = 5` with edges `0 to 1, 1 to 2, 2 to 0, 2 to 3, 3 to 4, 4 to 3`. The walk goes 0, 1, 2, 3, 4 with entries 0 to 4. From 4 the edge back to 3 is on the stack, so `low[4] = 3`. Vertex 4 is not its own group. At vertex 3, `low[3] = 3` equals its entry, so vertices 4 and 3 pop as one group. Vertex 0 finishes last with `low = 0`, which pops 2, 1 and 0 as the second group. The answer is 2.
