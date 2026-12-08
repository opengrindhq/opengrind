## Check every ancestor of p against q's path

Climb from `p`, starting with `p` itself. For each node you reach, climb from `q` to the root and look for it. The first node of `p`'s path that also lies on `q`'s path is the lowest shared one, because `p`'s path is walked from the bottom up. With `h` the tree's height this is `O(h^2)` time and `O(1)` space. On a long chain `h` is close to `n`, so it is too slow for the largest inputs.

## Remember p's ancestors

Climb from `p` to the root once and put every node, `p` included, into a set. Then climb from `q`, `q` included. The first node already in the set is the answer. `O(h)` time and `O(h)` space.

## Even out the depths, then climb together

Count each node's depth by climbing to the root. Move the deeper node up until both depths match. Now the two nodes are the same distance below their lowest common ancestor, so moving both up one step at a time brings them onto it on the same step. `O(h)` time, `O(1)` space.

## Two climbers that swap starting points

Put pointer `a` on `p` and pointer `b` on `q`, and move both up every step. When a pointer steps past the root (to `-1`), restart it at the other node: `a` goes to `q`, `b` goes to `p`. Pointer `a` walks `p`'s path and then `q`'s path; `b` walks the same two paths in the other order. Both totals are equal, and the parts above the answer are shared, so the first step where they stand on the same node is the answer. The tree is connected, so they always meet, at the root at the latest. `O(h)` time, `O(1)` space, and no depth counting.

Example 1: `parent = [2, 7, 5, 4, 2, -1, 4, 5]`, `p = 6`, `q = 0`. Node 5 is the root.

| Step | a | b |
|---|---|---|
| 0 | 6 | 0 |
| 1 | 4 | 2 |
| 2 | 2 | 5 |
| 3 | 5 | -1 |
| 4 | -1 | 6 (restart at p) |
| 5 | 0 (restart at q) | 4 |
| 6 | 2 | 2 |

They meet at node 2 on step 6, and 2 is the answer.
