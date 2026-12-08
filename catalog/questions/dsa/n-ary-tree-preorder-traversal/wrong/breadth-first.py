def preorder(root):
    # Wrong on purpose: visits the tree level by level instead of each subtree in turn.
    if root is None:
        return []
    out = []
    queue = [root]
    i = 0
    while i < len(queue):
        node = queue[i]
        i += 1
        out.append(node.val)
        queue.extend(node.children)
    return out
