def search_b_s_t(root: TreeNode, val: int) -> TreeNode:
    node, last = root, root
    while node is not None and node.val != val:
        last = node
        node = node.left if val < node.val else node.right
    return node if node is not None else last
