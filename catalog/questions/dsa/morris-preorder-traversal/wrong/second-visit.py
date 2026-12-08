def preorder_traversal(root):
    # Wrong on purpose: records each node on its second visit, which is inorder.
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
                pred.right = cur
                cur = cur.left
            else:
                pred.right = None
                out.append(cur.val)
                cur = cur.right
    return out
