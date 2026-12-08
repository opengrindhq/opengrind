## Take edges cheapest first, skipping loops

Sort the edges by weight, from cheapest to dearest. Go through them in that order. For each edge, check whether its two nodes are already connected through the edges kept so far. If they are, keeping this edge would close a loop, so skip it. If they are not, keep it and add its weight to the total.

Why is this right? Take the cheapest edge that does not close a loop. Any spanning tree that leaves it out must include some dearer edge across the same cut, and swapping that dearer edge for this one keeps the tree valid and no heavier. So the cheapest safe edge is always part of a best tree.

Checking whether two nodes are connected is done with a union-find structure, which is almost constant time per check. Sorting costs `O(E log E)`, so the total is `O(E log E)` time and `O(V + E)` space.

## Walkthrough

Take the first example, with edges of weight 1, 2, 3 and 10. Sorted, they are 0-1 (1), 1-2 (2), 2-3 (3), then 0-3 (10). Keep 0-1, since its nodes are separate. Keep 1-2, joining node 2. Keep 2-3, joining node 3. The edge 0-3 would close a loop, because 0 and 3 are already connected, so skip it. The total is 1 + 2 + 3 = 6.
