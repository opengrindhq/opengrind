## Sweep again until nothing changes

Walk the whole tree and cut every leaf that holds the target. A cut can turn its parent into a new target leaf, so walk again. Stop when a walk cuts nothing. Each walk is O(n), but there can be as many walks as the tree is tall, so the total is O(n * h), where h is the height. At 3000 nodes the worst case, a single leaning line, is about 4.5 million steps, which is fast enough, so this is a fair answer. It is still not the optimal one.

On the first example, `root = [1, 4, 4, 4, 5]` and `target = 4`:

| Walk | What is cut | Left after |
|---|---|---|
| 1 | the 4 under the left child, and the right 4 | 1, with left 4 holding 5 |
| 2 | nothing | stop |

## Visit children before parents

Each cut only matters to the node above it, so judge every node after its children. List the nodes with each parent before its children, using a stack. Then go through the list backwards. By the time a node is reached, every child has either been cut or kept, so one check settles it: if it has no children left and holds the target, mark it as cut and clear it from its parent.

On the first example, the backward pass judges the 5 (kept), the 4 under the left child (cut), the left 4 (kept, because the 5 is still there), and the right 4 (cut). The root, 1, stays.

Each node is listed once and checked once: O(n) time and O(n) space for the list. The stack keeps the walk safe on a deep tree.
