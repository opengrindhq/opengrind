def create_binary_tree(descriptions: list[list[int]]) -> TreeNode:
    # Wrong on purpose: the parent in the first description is taken to be the root.
    nodes = {}
    for parent, child, is_left in descriptions:
        if parent not in nodes:
            nodes[parent] = TreeNode(parent, None, None)
        if child not in nodes:
            nodes[child] = TreeNode(child, None, None)
        if is_left == 1:
            nodes[parent].left = nodes[child]
        else:
            nodes[parent].right = nodes[child]
    return nodes[descriptions[0][0]]
