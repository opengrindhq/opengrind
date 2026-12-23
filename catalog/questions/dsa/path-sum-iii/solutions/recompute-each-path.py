def path_sum(root, target_sum: int) -> int:
    if root is None:
        return 0
    parent = {root: None}
    order = [root]
    for node in order:
        for child in (node.left, node.right):
            if child is not None:
                parent[child] = node
                order.append(child)
    found = 0
    for end in order:
        starts, sums = [], []  # every node a path ending here can start at, and that path's sum
        start = end
        while start is not None:
            # Add the values from end up to start again each time, instead of reusing a total.
            total = 0
            node = end
            while True:
                total += node.val
                if node is start:
                    break
                node = parent[node]
            starts.append(start)
            sums.append(total)
            if total == target_sum:
                found += 1
            start = parent[start]
    return found
