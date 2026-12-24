def search_b_s_t(root: TreeNode, val: int) -> TreeNode:
    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        value = node.val
        if value == val:
            return node
        stack.append(node.left)
        stack.append(node.right)
    return None
