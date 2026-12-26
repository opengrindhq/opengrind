def count_pairs(root, distance: int) -> int:
    adj = {}
    leaves = []

    def build(node, parent):
        if not node:
            return
        adj[node] = []
        if parent:
            adj[node].append(parent)
            adj[parent].append(node)
        if not node.left and not node.right:
            leaves.append(node)
        build(node.left, node)
        build(node.right, node)

    build(root, None)

    leaf_set = set(leaves)
    total = 0

    for leaf in leaves:
        # found: the other leaves at most distance links from this one.
        found = []
        queue = [(leaf, 0)]
        visited = {leaf}
        # The loop also reaches what it adds to the queue, nearest nodes first.
        for curr, dist in queue:
            if dist > 0 and curr in leaf_set:
                found.append(curr)
            if dist < distance:
                for neighbor in adj[curr]:
                    if neighbor not in visited:
                        visited.add(neighbor)
                        queue.append((neighbor, dist + 1))
        total += len(found)

    # Each pair was found twice, once from each of its leaves.
    return total // 2
