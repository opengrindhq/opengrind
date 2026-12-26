def find_closest_leaf(root, k):
    # Wrong on purpose: searches down from the target only, never up to a parent.
    stack = [root]
    target = None
    while stack:
        current = stack.pop()
        if current.val == k:
            target = current
        stack.extend(c for c in (current.left, current.right) if c is not None)
    ring = [target]
    edges = 0  # from the target down to every node on this ring
    while True:
        leaves = [n.val for n in ring if n.left is None and n.right is None]
        if leaves:
            return min(leaves)
        ring = [c for n in ring for c in (n.left, n.right) if c is not None]
        edges += 1
