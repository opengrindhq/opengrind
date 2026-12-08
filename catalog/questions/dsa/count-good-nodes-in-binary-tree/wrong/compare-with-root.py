def good_nodes(root: TreeNode) -> int:
    # Wrong on purpose: compares every node with the root only, ignoring the nodes between them.
    if root is None:
        return 0
    count = 0
    stack = [root]
    while stack:
        node = stack.pop()
        if node.val >= root.val:
            count += 1
        for child in (node.left, node.right):
            if child is not None:
                stack.append(child)
    return count
