def replace_value_in_tree(root):
    root.val = 0  # the root has no cousins
    level = [root]
    while level:
        # Read every sibling group and the total of the next level before any value is written.
        groups = []
        next_total = 0
        for node in level:
            children = [child for child in (node.left, node.right) if child is not None]
            children_sum = sum(child.val for child in children)
            groups.append((children, children_sum))
            next_total += children_sum
        # A child's cousins are the next level's total minus its siblings, itself included.
        for children, children_sum in groups:
            cousins_sum = next_total - children_sum
            for child in children:
                child.val = cousins_sum
        level = [child for children, _ in groups for child in children]
    return root
