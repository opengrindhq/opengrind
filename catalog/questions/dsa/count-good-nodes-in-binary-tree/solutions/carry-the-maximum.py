def good_nodes(root: TreeNode) -> int:
    if root is None:
        return 0
    count = 0
    stack = [(root, -(10**9))]  # the largest value on the path above each node
    while stack:
        node, above = stack.pop()
        if node.val >= above:
            count += 1
        for child in (node.left, node.right):
            if child is not None:
                stack.append((child, max(above, node.val)))
    return count
