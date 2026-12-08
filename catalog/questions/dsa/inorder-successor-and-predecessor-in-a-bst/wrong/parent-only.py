def inorder_neighbors(root: TreeNode, key: int) -> list[int]:
    # Wrong on purpose: when a side of the key is empty, only the key's parent is considered.
    parent = None
    node = root
    while node.val != key:
        parent = node
        node = node.left if key < node.val else node.right
    pred, succ = -1, -1
    if node.left:
        cur = node.left
        while cur.right:
            cur = cur.right
        pred = cur.val
    elif parent is not None and parent.val < key:
        pred = parent.val
    if node.right:
        cur = node.right
        while cur.left:
            cur = cur.left
        succ = cur.val
    elif parent is not None and parent.val > key:
        succ = parent.val
    return [pred, succ]
