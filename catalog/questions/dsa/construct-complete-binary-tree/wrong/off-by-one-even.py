def construct_complete_tree(values):
    # Wrong on purpose: the loop stops early, so on an even count the last parent misses its left child.
    nodes = [TreeNode(v, None, None) for v in values]
    for i in range((len(values) - 1) // 2):
        if 2 * i + 1 < len(values):
            nodes[i].left = nodes[2 * i + 1]
        if 2 * i + 2 < len(values):
            nodes[i].right = nodes[2 * i + 2]
    return nodes[0]
