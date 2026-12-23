def walk(node, order):
    if node is None:
        return
    walk(node.left, order)
    order.append(node)
    walk(node.right, order)


def inorder_successor(root, p):
    nodes = []
    walk(root, nodes)
    for i, node in enumerate(nodes):
        if node.val == p.val:
            return nodes[i + 1] if i + 1 < len(nodes) else None
    return None
