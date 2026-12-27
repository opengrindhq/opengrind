def inorder_successor(root, target):
    # Wrong on purpose: returns the smallest value above the target, as if the tree were a search tree.
    best = -1
    stack = [root]
    while stack:
        cur = stack.pop()
        if cur is None:
            continue
        if cur.val > target and (best == -1 or cur.val < best):
            best = cur.val
        stack.append(cur.left)
        stack.append(cur.right)
    return best
