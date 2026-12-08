def remove_leaf_nodes(root, target):
    # Sweep the whole tree, cutting every target leaf, and repeat until a sweep cuts nothing.
    while True:
        cut = False
        stack = [(None, None, root)]
        while stack:
            parent, side, node = stack.pop()
            if node is None:
                continue
            if node.left is None and node.right is None and node.val == target:
                cut = True
                if parent is None:
                    return None
                setattr(parent, side, None)
                continue
            stack.append((node, "left", node.left))
            stack.append((node, "right", node.right))
        if not cut:
            return root
