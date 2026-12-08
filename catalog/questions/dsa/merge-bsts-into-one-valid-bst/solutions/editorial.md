## Hang each tree, then check the order

Start by finding the root. Each tree except the final one must hang under a leaf that holds its root value. So map every root value to its tree, then look at every leaf. A leaf whose value is some other tree's root is a place where that tree hangs.

Three things must hold for a valid answer.

- Each root value is used at most once. If two leaves hold the same value, one of them stays behind as a duplicate, and no order is strict. So return null.
- Exactly one tree is left with nothing hanging from it. That tree is the root. If there is none, the trees form a loop. If there are two or more, they can't be joined into one tree.
- After the hanging, the final tree is a valid binary search tree.

The last check is the one most people miss. Walk the final tree in order, which means left subtree, node, then right subtree, and check the values rise strictly. An in-order walk compares every node with all its ancestors at once. Checking each node only against its parent would miss a value that breaks a higher ancestor.

On example 1, `trees = [[9, 4], [4, 1, 7]]`, the leaf 4 of the first tree is the root of the second. The root 4 of the second tree is hung under a leaf, so that tree is not the final root. Nothing hangs under 9, so the first tree is the root. Hang the second tree under the 4. The in-order walk is 1, 4, 7, 9, which rises strictly and reaches all four nodes, so the answer is `[9, 4, null, 1, 7]`.

Each leaf is handled once and each node is walked once, so the time is linear in the total number of nodes. The walk is iterative, so a path 50,000 nodes long doesn't overflow the stack.
