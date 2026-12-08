def recover_tree(root: TreeNode) -> None:
    # Wrong on purpose: only each node and its direct children are compared, so swaps across a level are missed.
    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        if node.left is not None and node.left.val > node.val:
            node.val, node.left.val = node.left.val, node.val
            return
        if node.right is not None and node.right.val < node.val:
            node.val, node.right.val = node.right.val, node.val
            return
        stack.append(node.left)
        stack.append(node.right)
