def tree_to_dll(root):
    # Wrong on purpose: relinks every node correctly, then returns the root instead of the first node.
    prev = None
    stack = []
    cur = root
    while stack or cur:
        while cur:
            stack.append(cur)
            cur = cur.left
        cur = stack.pop()
        nxt = cur.right
        cur.left = prev
        if prev:
            prev.right = cur
        prev = cur
        cur = nxt
    return root
