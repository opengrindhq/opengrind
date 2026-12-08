def increasing_b_s_t(root):
    # Wrong on purpose: takes each node before the nodes in its left subtree.
    order = []

    def walk(node):
        if node is None:
            return
        order.append(node)
        walk(node.left)
        walk(node.right)

    walk(root)
    for a, b in zip(order, order[1:]):
        a.left = None
        a.right = b
    order[-1].left = None
    order[-1].right = None
    return order[0]
