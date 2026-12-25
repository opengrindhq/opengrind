def find_closest_leaf(root, k):
    # Link each node to its parent, so the search can go up as well as down.
    parent = {}
    target = None
    stack = [root]
    while stack:
        current = stack.pop()
        if current.val == k:
            target = current
        for child in (current.left, current.right):
            if child is not None:
                parent[id(child)] = current
                stack.append(child)
    seen = {id(target)}
    ring = [target]
    edges = 0  # from the target to every node on this ring
    while True:
        leaves = [n.val for n in ring if n.left is None and n.right is None]
        if leaves:
            return min(leaves)
        outer = []
        for node in ring:
            for near in (node.left, node.right, parent.get(id(node))):
                if near is not None and id(near) not in seen:
                    seen.add(id(near))
                    outer.append(near)
        ring = outer
        edges += 1
