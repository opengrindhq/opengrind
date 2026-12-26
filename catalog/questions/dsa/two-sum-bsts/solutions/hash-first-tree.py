def two_sum_bsts(root1, root2, target):
    # Remember every value of the first tree, then look up each partner from the second tree.
    first = set()
    pending = [root1]
    while pending:
        node = pending.pop()
        first.add(node.val)
        if node.left is not None:
            pending.append(node.left)
        if node.right is not None:
            pending.append(node.right)
    pending = [root2]
    while pending:
        node = pending.pop()
        need = target - node.val
        if need in first:
            return True
        if node.left is not None:
            pending.append(node.left)
        if node.right is not None:
            pending.append(node.right)
    return False
