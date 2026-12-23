def find_target(root, k):
    pending = [root] if root is not None else []
    while pending:
        node = pending.pop()
        partner = k - node.val
        if partner != node.val:
            cur = root
            while cur is not None and cur.val != partner:
                cur = cur.left if partner < cur.val else cur.right
            if cur is not None:
                return True
        if node.left is not None:
            pending.append(node.left)
        if node.right is not None:
            pending.append(node.right)
    return False
