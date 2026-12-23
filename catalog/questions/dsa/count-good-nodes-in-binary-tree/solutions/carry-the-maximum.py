def good_nodes(root: TreeNode) -> int:
    if root is None:
        return 0
    count = 0
    # Each entry pairs a node with the largest value on the path above it. Nothing is above the root.
    stack = [(root, float("-inf"))]
    while stack:
        node, above = stack.pop()
        if node.val >= above:
            count += 1
        # The largest value above each child: this node is on its path now too.
        best = max(above, node.val)
        for child in (node.left, node.right):
            if child is not None:
                stack.append((child, best))
    return count
