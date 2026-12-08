from itertools import combinations


def min_camera_cover(root) -> int:
    nodes, around = [], {}
    stack = [(root, None)]
    while stack:
        node, parent = stack.pop()
        nodes.append(node)
        # A camera on any of these nodes watches this one.
        around[id(node)] = [node] + ([parent] if parent else []) + [c for c in (node.left, node.right) if c]
        for child in (node.left, node.right):
            if child:
                stack.append((child, node))
    for k in range(len(nodes) + 1):
        for cameras in combinations(nodes, k):
            chosen = {id(c) for c in cameras}
            if all(any(id(w) in chosen for w in around[id(node)]) for node in nodes):
                return k
    return len(nodes)
