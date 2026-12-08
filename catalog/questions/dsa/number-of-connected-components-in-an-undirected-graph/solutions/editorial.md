## Relabel the groups on each edge

Give every node its own label, so there are `n` groups at the start. Take the edges one at a time. For an edge `[a, b]`, if the two nodes have different labels, rename every node that carries `b`'s label to `a`'s label. Two groups have become one. When all edges are done, count the distinct labels.

This is correct, because after each edge every linked node shares one label. An edge can cost a full scan of all `n` labels, so the time is O(n * m) and the space is O(n).

## Merge groups with union-find

The same merging works without renaming. Keep a parent pointer for each node, starting with every node as its own root. For an edge, follow parents from each end to find its root. If the two roots differ, point one at the other and count one fewer group. If they match, the edge closes a loop and changes nothing. Path compression, where each node skips to its grandparent as we walk up, keeps the walks short.

The time is close to linear in `n + m`, and the space is O(n).

## Walk through

Take example 1: `n = 5` and edges `[0, 1]`, `[1, 2]`, `[3, 4]`. Start with 5 groups. Edge `[0, 1]` joins two groups: 4. Edge `[1, 2]` joins two more: 3. Edge `[3, 4]` joins two: 2. The answer is 2.
