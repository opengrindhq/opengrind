## Walk up from every node

For each node, follow its parent links up to the root, and check that no value on the way is bigger than the node. A node is good when every check passes. This is correct, and it needs a parent link for each node, so the tree is first walked once to record them. Each node's walk is as long as its depth, so the total is O(n · depth) time. A tree of 100,000 nodes can be a single chain, so the depth is also 100,000 and the work is about five billion steps, far too much.

## Carry the largest value down

Walk the tree from the root, and give each node a number: the largest value on the path above it. The root has nothing above it, so its number is the smallest possible value.

A node is good exactly when its value is at least that number. Then the children get the larger of the number and the node's own value, because that is the biggest value now on their path. Each node is visited once, and the walk can use an explicit stack, so the depth of the tree does not limit it.

Walk through the second example, `[7, 7, 7]`, which has three good nodes. The root gets the number minus infinity, so it is good, and it passes 7 down. Each child has 7 above it. Its value, 7, is at least 7, so it is good too. The count is 3.

Each node is handled once with constant work, so the time is O(n). The stack holds at most the depth of the tree, so the space is O(depth), which is O(n) in the worst case.
