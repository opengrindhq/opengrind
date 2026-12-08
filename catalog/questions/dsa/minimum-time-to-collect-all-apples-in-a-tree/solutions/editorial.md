## Walk up from each apple

For every apple, follow the parent links up to vertex 0 and mark each vertex passed on the way (not vertex 0 itself). Each marked vertex stands for the edge above it. Every edge that must be walked is marked by at least one apple, so the answer is two seconds for each marked edge.

This is correct, but the walks overlap. On a line of `n` vertices with apples everywhere, the walks add up to about `n²` steps: O(n · depth) time, O(n) space.

## Check each branch once, from the far end back

Walk the tree once, from vertex 0 outward, so every parent comes before its children. Then go through that order backwards, so every child is finished before its parent.

Mark a vertex as needed if it holds an apple or any child is needed. A needed vertex other than vertex 0 means its edge up to the parent is walked twice: add two seconds, and mark the parent as needed.

On the example with `n = 5`, edges `0-1, 1-2, 1-3, 3-4` and apples at vertices 2 and 4, the order from vertex 0 is `0, 1, 2, 3, 4`. Going backwards: vertex 4 holds an apple, so add 2 and mark vertex 3. Vertex 3 is needed, so add 2 and mark vertex 1. Vertex 2 holds an apple, so add 2 and mark vertex 1 again. Vertex 1 is needed, so add 2. Total: 8 seconds.

Each vertex is handled a constant number of times: O(n) time and O(n) space.
