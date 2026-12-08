def connect(root):
    depth = [root] if root else []
    while depth:
        for a, b in zip(depth, depth[1:]):
            a.next = b
        depth = [child for node in depth for child in (node.left, node.right) if child]
    return root
