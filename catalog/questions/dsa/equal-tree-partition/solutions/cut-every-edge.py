def can_split_evenly(root):
    # Gather every node, and the whole tree's total.
    nodes = []
    total = 0
    stack = [root]
    while stack:
        node = stack.pop()
        nodes.append(node)
        total += node.val
        for child in (node.left, node.right):
            if child is not None:
                stack.append(child)
    # Cut above each node other than the root: sum the piece below it.
    for node in nodes[1:]:
        below = 0
        stack = [node]
        while stack:
            cur = stack.pop()
            below += cur.val
            for child in (cur.left, cur.right):
                if child is not None:
                    stack.append(child)
        if 2 * below == total:
            return True
    return False
