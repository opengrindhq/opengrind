def build_avl(values: list[int]):
    # Wrong on purpose: plain binary search tree insertion, never rebalanced.
    root = None
    for value in values:
        if root is None:
            root = TreeNode(value, None, None)
            continue
        node = root
        while True:
            if value < node.val:
                if node.left is None:
                    node.left = TreeNode(value, None, None)
                    break
                node = node.left
            else:
                if node.right is None:
                    node.right = TreeNode(value, None, None)
                    break
                node = node.right
    return root
