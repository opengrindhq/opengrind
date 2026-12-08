def tree_to_dll(root):
    head = None
    prev = None
    cur = root
    while cur is not None:
        if cur.left is None:
            nxt = cur.right
            if prev is None:
                head = cur
            else:
                prev.right = cur
                cur.left = prev
            prev = cur
            cur = nxt
        else:
            pred = cur.left
            while pred.right is not None and pred.right is not cur:
                pred = pred.right
            if pred.right is None:
                pred.right = cur
                cur = cur.left
            else:
                pred.right = None
                nxt = cur.right
                if prev is None:
                    head = cur
                else:
                    prev.right = cur
                    cur.left = prev
                prev = cur
                cur = nxt
    return head
