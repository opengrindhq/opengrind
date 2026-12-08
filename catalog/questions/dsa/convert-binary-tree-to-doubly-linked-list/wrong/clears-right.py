def tree_to_dll(root):
    # Wrong on purpose: cuts the right pointer before walking on, so the right subtree is lost.
    head = None
    prev = None
    stack = []
    cur = root
    while stack or cur:
        while cur:
            stack.append(cur)
            cur = cur.left
        cur = stack.pop()
        cur.left = prev
        if prev:
            prev.right = cur
        else:
            head = cur
        prev = cur
        cur.right = None
        cur = cur.right
    return head
