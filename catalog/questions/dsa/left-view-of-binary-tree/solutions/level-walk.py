def left_side_view(root):
    result = []
    level = [root] if root is not None else []
    while level:
        # level reads left to right, so its first node is the one furthest left.
        result.append(level[0].val)
        next_level = []
        for node in level:
            if node.left is not None:
                next_level.append(node.left)
            if node.right is not None:
                next_level.append(node.right)
        level = next_level
    return result
