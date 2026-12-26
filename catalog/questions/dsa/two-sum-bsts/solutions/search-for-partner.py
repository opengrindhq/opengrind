def two_sum_bsts(root1, root2, target):
    # For each value of the first tree, search the second tree for its partner.
    pending = [root1]
    while pending:
        node = pending.pop()
        need = target - node.val
        cur = root2
        while cur is not None and cur.val != need:
            cur = cur.left if need < cur.val else cur.right
        if cur is not None:
            return True
        if node.left is not None:
            pending.append(node.left)
        if node.right is not None:
            pending.append(node.right)
    return False
