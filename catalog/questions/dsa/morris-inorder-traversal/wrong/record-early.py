def inorder_traversal(root):
    # Wrong on purpose: records a node as soon as its left subtree is linked.
    out = []
    cur = root
    while cur is not None:
        if cur.left is None:
            out.append(cur.val)
            cur = cur.right
        else:
            pred = cur.left
            while pred.right is not None and pred.right is not cur:
                pred = pred.right
            if pred.right is None:
                out.append(cur.val)
                pred.right = cur
                cur = cur.left
            else:
                pred.right = None
                cur = cur.right
    return out
