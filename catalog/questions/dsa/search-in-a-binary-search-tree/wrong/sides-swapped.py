def search_b_s_t(root: TreeNode, val: int) -> TreeNode:
    node = root
    while node is not None and node.val != val:
        node = node.right if val < node.val else node.left
    return node
