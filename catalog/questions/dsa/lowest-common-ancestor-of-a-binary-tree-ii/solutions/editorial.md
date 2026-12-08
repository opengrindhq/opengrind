## Record parents, then climb from the second value

Walk the tree once, with an explicit stack, and note each node's parent. Keep the set of values seen. If either `p` or `q` is missing from that set, there is no answer, so return an empty list.

Otherwise, collect `p` and all of its ancestors into a set, counting `p` itself. Then start at `q` and climb toward the root until you land on a node in that set. The first such node is the lowest common ancestor. If `q` is above `p`, the climb from `q` meets `p` right away.

On the first example, `root = [6, 2, 9, 0, 4, 7, null, null, null, 3, 5]` with `p = 3` and `q = 5`: the ancestors of 3 are 3, 4, 2 and 6. Climbing from 5 gives 5, then 4, which is in the set. The answer is 4.

Time is O(n) for the walk. Space is O(n) for the parents and the ancestor set.
