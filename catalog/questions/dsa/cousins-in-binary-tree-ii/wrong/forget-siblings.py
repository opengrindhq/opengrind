def replace_value_in_tree(root):
    # Wrong on purpose: a node takes its level's total minus only its own value, so its siblings are counted as cousins.
    root.val = 0
    level = [root]
    while level:
        next_level = [child for node in level for child in (node.left, node.right) if child is not None]
        next_total = sum(child.val for child in next_level)
        for child in next_level:
            child.val = next_total - child.val
        level = next_level
    return root
