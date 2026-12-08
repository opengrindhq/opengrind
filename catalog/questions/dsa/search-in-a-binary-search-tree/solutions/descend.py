def search_b_s_t(root: TreeNode, val: int) -> TreeNode:
    node = root
    while node is not None and node.val != val:
        node = node.left if val < node.val else node.right
    return node
