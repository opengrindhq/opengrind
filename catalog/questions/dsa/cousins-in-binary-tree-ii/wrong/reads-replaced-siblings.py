def replace_value_in_tree(root):
    # Wrong on purpose: each child reads its sibling group's total at the moment it is replaced,
    # so the children written first are counted with their new values.
    root.val = 0
    level = [root]
    while level:
        groups = [[child for child in (node.left, node.right) if child is not None] for node in level]
        next_total = sum(child.val for children in groups for child in children)
        next_level = []
        for children in groups:
            for child in children:
                children_sum = sum(sibling.val for sibling in children)
                child.val = next_total - children_sum
            next_level.extend(children)
        level = next_level
    return root
