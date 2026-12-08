## Search the whole tree for each parent

To climb from a node, you need its parent. Without a stored map, the only way to find a parent is to search the whole tree for the node that has it as a child. Repeat that until the root, do the same for the destination, and then drop the part of the two root paths they share. What is left is the walk: U for each step up from the start, then the moves down to the destination.

This is correct, but every climb step searches the whole tree again. With a deep tree, that is O(n × d) time, where d is the depth, and O(h) space, where h is the height of the tree.

## Record each parent, then climb to the meeting point

Walk the tree once and record, for each node, its parent and the side it hangs from. Then:

1. Climb from the start to the root, collecting every value on the way.
2. Climb from the destination. Each step records a move, until you reach a value you collected in step 1. That value is the lowest common ancestor, and the walk meets there.
3. Write one U for each step from the start up to that ancestor. Then write the recorded moves in reverse, so they run from the top down to the destination.

Walk through example 1, with the tree 5 at the root, 3 and 8 below it, 1 and 4 under 3, 2 and 6 under 4, 9 under 8 on the right, and 7 under 9 on the left. The start is 2 and the destination is 7.

| Step | Node | Collected or recorded |
|---|---|---|
| Climb from 2 | 2, 4, 3, 5 | the start's ancestors |
| Climb from 7 | 7 to 9 (L), 9 to 8 (R), 8 to 5 (R) | 5 is in the set, so 5 is the common ancestor |
| Climb from 2 to 5 | 3 U steps | UUU |
| Reverse the recorded moves | R, R, L | RRL |

The answer is UUURRL. The walk takes O(n) time to build the parent map and climb, and O(n) space for it.
