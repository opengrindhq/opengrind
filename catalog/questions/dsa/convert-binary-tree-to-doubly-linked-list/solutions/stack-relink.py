def tree_to_dll(root):
    head = None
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
        else:
            head = cur
        prev = cur
        cur = nxt
    return head
