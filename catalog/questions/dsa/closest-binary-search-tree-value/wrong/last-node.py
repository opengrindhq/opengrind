def closest_value(root: TreeNode, target: int) -> int:
    # Wrong on purpose: returns the last node the search reaches, without comparing distances.
    last = None
    node = root
    while node is not None:
        last = node.val
        node = node.left if target < node.val else node.right
    return last
