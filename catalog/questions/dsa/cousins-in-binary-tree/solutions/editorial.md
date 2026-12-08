## Record the depth and parent of x and y in one walk

Two nodes are cousins when they are at the same depth and their parents are different. Both facts are about each node alone, so one walk of the tree can collect them. Start at the root with depth 0 and no parent. Pass each node's value down to its children as their parent, and add one to the depth for each step down. When the walk reaches `x` or `y`, note its depth and its parent's value.

The root has no parent, so give it a value that no node can have. At the end, compare the two recorded depths and the two recorded parents.

Take the second example, `[5, 3, 8, 1, 4, null, 9]` with `x = 4` and `y = 9`. The walk visits 5 (depth 0), then 3 (depth 1), 1 (depth 2), and finds 4 at depth 2 under 3. Back at the root it visits 8 (depth 1), then finds 9 at depth 2 under 8. Both are at depth 2, and their parents, 3 and 8, differ. The answer is true.

Time is O(n), since every node is visited once. Space is O(h) for the recursion, where h is the tree's height, plus two stored pairs.
