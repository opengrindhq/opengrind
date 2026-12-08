def largest_path_value(colors: str, edges: list[list[int]]) -> int:
    n = len(colors)
    out = [[] for _ in range(n)]
    waiting = [0] * n
    for a, b in edges:
        out[a].append(b)
        waiting[b] += 1
    # tally[v][c]: the most nodes of color c on any path that ends at v.
    tally = [[0] * 26 for _ in range(n)]
    order = [v for v in range(n) if waiting[v] == 0]
    best = 0
    head = 0
    while head < len(order):
        v = order[head]
        head += 1
        c = ord(colors[v]) - 97
        tally[v][c] += 1
        best = max(best, tally[v][c])
        row = tally[v]
        for w in out[v]:
            tally[w] = [x if x > y else y for x, y in zip(tally[w], row)]
            waiting[w] -= 1
            if waiting[w] == 0:
                order.append(w)
    return best if len(order) == n else -1
