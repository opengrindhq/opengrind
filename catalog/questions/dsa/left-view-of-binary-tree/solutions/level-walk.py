def left_side_view(root):
    result = []
    level = [root] if root is not None else []
    while level:
        result.append(level[0].val)
        level = [child for node in level for child in (node.left, node.right) if child is not None]
    return result
