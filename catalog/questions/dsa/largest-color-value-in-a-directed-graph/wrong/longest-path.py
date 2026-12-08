def largest_path_value(colors: str, edges: list[list[int]]) -> int:
    n = len(colors)
    out = [[] for _ in range(n)]
    waiting = [0] * n
    for a, b in edges:
        out[a].append(b)
        waiting[b] += 1
    # Longest path by number of nodes, remembering the step before each node.
    length = [1] * n
    via = [-1] * n
    order = [v for v in range(n) if waiting[v] == 0]
    head = 0
    while head < len(order):
        v = order[head]
        head += 1
        for w in out[v]:
            if length[v] + 1 > length[w]:
                length[w] = length[v] + 1
                via[w] = v
            waiting[w] -= 1
            if waiting[w] == 0:
                order.append(w)
    if len(order) < n:
        return -1
    end = max(range(n), key=lambda v: length[v])
    counts = [0] * 26
    v = end
    while v != -1:
        counts[ord(colors[v]) - 97] += 1
        v = via[v]
    return max(counts)
