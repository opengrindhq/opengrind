def two_sum_bsts(root1, root2, target):
    # For each value of the first tree, search the second tree for its partner.
    stack = [root1]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        need = target - node.val
        cur = root2
        while cur is not None:
            if cur.val == need:
                return True
            cur = cur.left if need < cur.val else cur.right
        stack.append(node.left)
        stack.append(node.right)
    return False
