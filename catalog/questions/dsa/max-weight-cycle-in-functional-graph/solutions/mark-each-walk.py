def max_cycle_weight(target: list[int], weight: list[int]) -> int:
    n = len(target)
    owner = [-1] * n
    position = [0] * n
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
        if owner[node] == start:
            total = sum(weight[v] for v in path[position[node]:])
            if best is None or total > best:
                best = total
    return best
