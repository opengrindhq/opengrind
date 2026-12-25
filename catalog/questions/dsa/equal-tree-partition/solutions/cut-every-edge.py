def can_split_evenly(root):
    # Gather every node, and the whole tree's sum.
    nodes = []
    whole = 0
    stack = [root]
    while stack:
        node = stack.pop()
        nodes.append(node)
        whole += node.val
        if node.left:
            stack.append(node.left)
        if node.right:
            stack.append(node.right)
    # Cut above each node other than the root: walk the piece below the cut and add it up.
    for node in nodes[1:]:
        below = 0
        walked = 0
        stack = [node]
        while stack:
            current = stack.pop()
            below += current.val
            walked += 1
            if current.left:
                stack.append(current.left)
            if current.right:
                stack.append(current.right)
        rest = whole - below
        if below == rest:
            return True
    return False
