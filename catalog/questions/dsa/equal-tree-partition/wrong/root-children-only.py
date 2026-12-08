def can_split_evenly(root):
    # Wrong on purpose: only the two edges that leave the root are tried as cuts.
    total = 0
    stack = [root]
    while stack:
        node = stack.pop()
        total += node.val
        for child in (node.left, node.right):
            if child is not None:
                stack.append(child)
    for child in (root.left, root.right):
        if child is None:
            continue
        below = 0
        stack = [child]
        while stack:
            cur = stack.pop()
            below += cur.val
            for grand in (cur.left, cur.right):
                if grand is not None:
                    stack.append(grand)
        if 2 * below == total:
            return True
    return False
