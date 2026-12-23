def recover_from_preorder(traversal: str) -> TreeNode:
    # Read every node first as (depth, value), in the order they were written.
    entries = []
    i = 0
    while i < len(traversal):
        depth = 0
        while traversal[i] == "-":
            depth += 1
            i += 1
        value = 0
        while i < len(traversal) and traversal[i].isdigit():
            value = value * 10 + int(traversal[i])
            i += 1
        entries.append((depth, value))

    nodes = [TreeNode(value) for _, value in entries]
    # Node 0 is the root. Every later node hangs from an earlier one.
    for k in range(1, len(entries)):
        depth = entries[k][0]
        # The parent is the nearest earlier node exactly one level up.
        j = k - 1
        while entries[j][0] != depth - 1:
            j -= 1
        node = nodes[k]
        parent = nodes[j]
        if parent.left is None:
            parent.left = node
        else:
            parent.right = node
    return nodes[0]
