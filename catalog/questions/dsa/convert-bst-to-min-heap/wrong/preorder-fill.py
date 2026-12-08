def bst_to_min_heap(root):
    # Wrong on purpose: writes the sorted values into the nodes in preorder, not row by row.
    nodes = []

    def walk(node):
        if node:
            nodes.append(node)
            walk(node.left)
            walk(node.right)

    walk(root)
    for node, value in zip(nodes, sorted(n.val for n in nodes)):
        node.val = value

    out = []

    def preorder(node):
        if node:
            out.append(node.val)
            preorder(node.left)
            preorder(node.right)

    preorder(root)
    return out
