def inorder_neighbors(root: TreeNode, key: int) -> list[int]:
    pred, succ = -1, -1
    node = root
    while node.val != key:
        if key < node.val:
            succ = node.val
            node = node.left
        else:
            pred = node.val
            node = node.right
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
