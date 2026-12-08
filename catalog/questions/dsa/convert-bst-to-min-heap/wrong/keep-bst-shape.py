def bst_to_min_heap(root):
    # Wrong on purpose: writes the sorted values back in order, so the tree stays a binary search tree.
    nodes = []

    def collect(node):
        if node:
            collect(node.left)
            nodes.append(node)
            collect(node.right)

    collect(root)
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
