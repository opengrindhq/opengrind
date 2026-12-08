def search_b_s_t(root: TreeNode, val: int) -> TreeNode:
    for node in (root, root.left, root.right):
        if node is not None and node.val == val:
            return node
    return None
