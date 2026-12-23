def largest_bst_size(root):
    nodes = []
    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        nodes.append(node)
        stack.append(node.left)
        stack.append(node.right)
    best = 0
    for top in nodes:
        # In-order values of this subtree; a search tree gives strictly increasing values.
        values = []
        path = []
        cur = top
        while path or cur is not None:
            while cur is not None:
                path.append(cur)
                cur = cur.left
            cur = path.pop()
            values.append(cur.val)
            cur = cur.right
        rising = all(values[i] < values[i + 1] for i in range(len(values) - 1))
        if rising:
            best = max(best, len(values))
    return best
