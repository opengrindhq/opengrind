def is_unival_tree(root: TreeNode) -> bool:
    target = root.val
    stack = [root]
    while stack:
        node = stack.pop()
        if node.val != target:
            return False
        if node.left:
            stack.append(node.left)
        if node.right:
            stack.append(node.right)
    return True
