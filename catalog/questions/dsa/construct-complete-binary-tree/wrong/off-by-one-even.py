def construct_complete_tree(values):
    # Wrong on purpose: the loop stops early, so on an even count the last parent misses its left child.
    n = len(values)
    nodes = [TreeNode(v, None, None) for v in values]
    stop = (n - 1) // 2
    for i in range(stop):
        left = 2 * i + 1
        right = 2 * i + 2
        if left < n:
            nodes[i].left = nodes[left]
        if right < n:
            nodes[i].right = nodes[right]
    return nodes[0]
