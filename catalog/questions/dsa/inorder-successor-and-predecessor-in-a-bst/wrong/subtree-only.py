def inorder_neighbors(root: TreeNode, key: int) -> list[int]:
    # Wrong on purpose: only looks inside the key's own subtrees, never at the nodes above it.
    node = root
    while node.val != key:
        node = node.left if key < node.val else node.right
    pred, succ = -1, -1
    if node.left:
        cur = node.left
        while cur.right:
            cur = cur.right
        pred = cur.val
    if node.right:
        cur = node.right
        while cur.left:
            cur = cur.left
        succ = cur.val
    return [pred, succ]
