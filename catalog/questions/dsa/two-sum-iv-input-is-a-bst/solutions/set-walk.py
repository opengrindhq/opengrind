def find_target(root, k):
    seen = set()
    pending = [root] if root is not None else []
    while pending:
        node = pending.pop()
        partner = k - node.val
        if partner in seen:
            return True
        seen.add(node.val)
        if node.left is not None:
            pending.append(node.left)
        if node.right is not None:
            pending.append(node.right)
    return False
