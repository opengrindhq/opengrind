def connect(root):
    # Wrong on purpose: links the children of each parent to each other, never the children of neighbouring parents.
    level = [root] if root else []
    while level:
        below = []
        for node in level:
            kids = [child for child in (node.left, node.right) if child]
            for a, b in zip(kids, kids[1:]):
                a.next = b
            below.extend(kids)
        level = below
    return root
