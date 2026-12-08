def can_color(n: int, edges: list[list[int]], m: int) -> bool:
    neighbors = [[] for _ in range(n)]
    for a, b in edges:
        neighbors[a].append(b)
        neighbors[b].append(a)
    color = [-1] * n

    def paint(v: int, used: int) -> bool:
        if v == n:
            return True
        # Colors never used so far are interchangeable, so only the next fresh one is worth trying.
        for c in range(min(m, used + 1)):
            if all(color[u] != c for u in neighbors[v]):
                color[v] = c
                if paint(v + 1, max(used, c + 1)):
                    return True
                color[v] = -1
        return False

    return paint(0, 0)
