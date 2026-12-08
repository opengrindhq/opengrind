## Walk the levels, drop the siblings

The cousins of a node are on its own level, but they are not its siblings. So walk the tree one level at a time, and remember each node's parent as you go. When you reach the level that holds the target, keep every node on that level whose parent is not the target's parent. Sort those values and return them.

This works because every node on one level has the same depth. The only thing that separates a cousin from a sibling is the parent, and the target's parent is the one fact you need.

The walk visits each node once, so the work is `O(n)` for the walk plus `O(k log k)` to sort the `k` cousins, which is `O(n log n)` in total. The queue holds at most one level at a time, so the space is `O(n)` in the worst case, when the tree is one wide level.

Walkthrough on the first example, `root = [5, 3, 8, 1, 4, null, 9]` and `target = 1`:

- Level 0: 5. No 1 here.
- Level 1: 3 (parent 5) and 8 (parent 5). No 1 here.
- Level 2: 1 (parent 3), 4 (parent 3), 9 (parent 8). The target is 1, and its parent is 3.
- Keep the nodes whose parent is not 3. Only 9 is left, so the answer is `[9]`.
