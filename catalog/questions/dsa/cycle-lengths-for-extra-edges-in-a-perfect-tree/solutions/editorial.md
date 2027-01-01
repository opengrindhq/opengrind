## Climb from the larger label until they meet

The cycle is the tree path between `a` and `b`, plus the extra edge. So we need the length of that path. But the tree can have a billion nodes, so we can't build it or search it.

The labels already hold the shape. The children of `v` are `2v` and `2v + 1`, so the parent of any label is half of it, rounded down. We can climb from any node with one division.

Which node should climb? Parents have smaller labels than their children. So every node above `b` has a label smaller than `b`. If `a` is the larger label, it can't be above `b`. The path must then go up from `a`.

So move the larger label to its parent and count one edge. What is left is the same question with a shorter path. Repeat until the two labels are equal.

The picture below runs this on the fourth example. Watch which of the two moves at each step.

<figure data-figure="climb"></figure>

### Why it's correct

Every climb crosses an edge that is on the path, so no edge is counted that shouldn't be. The climbs stop when the two labels are equal, and then no path is left. The count is the path's length. Add 1 for the extra edge.

A tempting shortcut is to take the smaller label as the node where the path turns. That only works when it really is above the other one. On the query `[9, 6]` it gives 2, but the answer is 6: node 6 is not on the way from 9 to the root.

### Cost

The tree has `n` levels, so each label climbs at most `n - 1` times. One query takes O(n) time, at most 58 climbs when `n` is 30. Beyond the output, the space is O(1).

This is fast enough here, and it is a good answer to give first.

## Compare the labels as binary routes

Can we skip the climbing? Write the labels in binary. Going to a left child doubles the label, which adds a 0 at the end. Going to a right child adds a 1.

So a label in binary is the route from the root: after the first 1, each 0 is a step left and each 1 a step right. Two routes run together for as long as their digits agree. The picture below shows both routes, then the part they share.

<figure data-figure="routes"></figure>

The digits two labels share at the front name the lowest node above both. It is called their lowest common ancestor.

A label's number of digits is its row in the tree, with the root in row 1. So three counts of digits give the answer, and we can find the shared front in three moves:

1. Shift the longer label right until both have the same number of digits. This climbs to the lower node's ancestor in the other node's row.
2. XOR the two. The highest 1 in the result marks the first digit that differs.
3. Shift that digit, and all after it, off the end. What remains is the shared front.

Watch the crossed-out digits in the picture below.

<figure data-figure="split"></figure>

With rows `da`, `db` and `dt` for the two nodes and the shared one, the cycle has `(da - dt) + (db - dt) + 1` edges.

### Why it's correct

Each digit belongs to one edge of the route, so dropping digits from the end is climbing. After the first move, both nodes are in the same row. From there they must climb the same number of edges, until every digit that differs is gone.

If one node is above the other, the two labels are equal after the first move. The XOR is then 0, nothing more is dropped, and the formula still holds.

Don't skip the first move. On `[9, 6]`, comparing `1001` with `110` unshifted lines up the wrong digits and gives 8, not 6.

### Cost

Counting bits, shifting and XOR each take constant time on a label under 2^30. So a query takes O(1) time, and the space beyond the output is O(1). In C++, counting the leading zeros of 0 is undefined, so the code handles equal labels on their own.
