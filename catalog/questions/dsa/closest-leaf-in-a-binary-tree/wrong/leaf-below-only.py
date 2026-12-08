def find_closest_leaf(root, k):
    # Wrong on purpose: searches down from the target only, never up to a parent.
    stack = [root]
    target = None
    while stack:
        node = stack.pop()
        if node.val == k:
            target = node
        stack.extend(c for c in (node.left, node.right) if c is not None)
    level = [target]
    while True:
        leaves = [n.val for n in level if n.left is None and n.right is None]
        if leaves:
            return min(leaves)
        level = [c for n in level for c in (n.left, n.right) if c is not None]
