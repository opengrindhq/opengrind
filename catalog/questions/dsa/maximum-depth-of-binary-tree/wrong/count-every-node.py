def max_depth(root: TreeNode | None) -> int:
    # Wrong on purpose: counts every node in the tree instead of the longest chain.
    count = 0
    stack = [root] if root is not None else []
    while stack:
        node = stack.pop()
        count += 1
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    return count
