def count_uniform_diagonals(root):
    nodes = [root] if root is not None else []
    for node in nodes:
        if node.left is not None:
            nodes.append(node.left)
        if node.right is not None:
            nodes.append(node.right)
    count = 0
    for i in range(len(nodes)):
        start = nodes[i]
        # Look through the list for a node whose right child is this one.
        parent = None
        j = 0
        while j < len(nodes) and parent is None:
            if nodes[j].right is start:
                parent = nodes[j]
            j += 1
        if parent is not None:
            continue
        uniform = True
        length = 0
        node = start
        while node is not None:
            length += 1
            if node.val != start.val:
                uniform = False
            node = node.right
        if uniform and length >= 2:
            count += 1
    return count
