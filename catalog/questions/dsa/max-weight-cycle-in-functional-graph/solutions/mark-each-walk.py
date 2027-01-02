def max_cycle_weight(target: list[int], weight: list[int]) -> int:
    n = len(target)
    owner = [-1] * n     # the walk that first reached each node
    position = [0] * n   # the node's place on that walk's path
    best = None
    for start in range(n):
        if owner[start] != -1:
            continue
        path = []
        node = start
        while owner[node] == -1:
            owner[node] = start
            position[node] = len(path)
            path.append(node)
            node = target[node]
        # Back at a node of this same walk: the cycle is the path from there on.
        if owner[node] == start:
            first = position[node]
            total = 0
            for i in range(first, len(path)):
                total += weight[path[i]]
            if best is None or total > best:
                best = total
    return best
