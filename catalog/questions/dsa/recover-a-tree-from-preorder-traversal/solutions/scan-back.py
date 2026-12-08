def recover_from_preorder(traversal: str) -> TreeNode:
    # Read every node first as (depth, value), in the order they were written.
    entries = []
    i = 0
    while i < len(traversal):
        depth = 0
        while traversal[i] == "-":
            depth += 1
            i += 1
        start = i
        while i < len(traversal) and traversal[i].isdigit():
            i += 1
        entries.append((depth, int(traversal[start:i])))

    nodes = [TreeNode(value) for _, value in entries]
    for k, (depth, _) in enumerate(entries):
        if depth == 0:
            continue
        # The parent is the nearest earlier node exactly one level up.
        j = k - 1
        while entries[j][0] != depth - 1:
            j -= 1
        parent = nodes[j]
        if parent.left is None:
            parent.left = nodes[k]
        else:
            parent.right = nodes[k]
    return nodes[0]
