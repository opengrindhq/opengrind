def distance_k(root, target, k):
    # Wrong on purpose: steps only down to children, never up to the parent.
    layer = [target]
    for _ in range(k):
        layer = [child for node in layer for child in (node.left, node.right) if child is not None]
    return [node.val for node in layer]
