def can_color(n: int, edges: list[list[int]], m: int) -> bool:
    # Wrong on purpose: each vertex takes the lowest free color, and an early choice is never revisited.
    neighbors = [[] for _ in range(n)]
    for a, b in edges:
        neighbors[a].append(b)
        neighbors[b].append(a)
    color = [-1] * n
    for v in range(n):
        taken = {color[u] for u in neighbors[v]}
        c = 0
        while c in taken:
            c += 1
        color[v] = c
    return max(color) < m
