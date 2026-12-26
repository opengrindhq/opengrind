def remove_leaf_nodes(root, target):
    # Wrong on purpose: one walk only. A parent that becomes a target leaf after its child is cut is never checked again.
    stack = [(None, None, root)]
    while stack:
        parent, side, node = stack.pop()
        if node is None:
            continue
        leaf = node.left is None and node.right is None
        if leaf and node.val == target:
            if parent is None:
                return None
            setattr(parent, side, None)
            continue
        stack.append((node, "left", node.left))
        stack.append((node, "right", node.right))
    return root
