def is_full_binary_tree(root):
    # Wrong on purpose: demands that every leaf sits on the same level, which is stricter than the rule.
    stack = [(root, 0)]
    leaf_depth = -1
    while stack:
        node, depth = stack.pop()
        if (node.left is None) != (node.right is None):
            return False
        if node.left is None:
            if leaf_depth == -1:
                leaf_depth = depth
            elif leaf_depth != depth:
                return False
        else:
            stack.append((node.left, depth + 1))
            stack.append((node.right, depth + 1))
    return True
