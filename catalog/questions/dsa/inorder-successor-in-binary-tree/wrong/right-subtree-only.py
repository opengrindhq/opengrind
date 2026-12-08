def inorder_successor(root, target):
    # Wrong on purpose: only looks inside the right subtree of the target.
    stack = [root]
    node = None
    while stack:
        cur = stack.pop()
        if cur is None:
            continue
        if cur.val == target:
            node = cur
            break
        stack.append(cur.left)
        stack.append(cur.right)
    if node is None or node.right is None:
        return -1
    cur = node.right
    while cur.left is not None:
        cur = cur.left
    return cur.val
