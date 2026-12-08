def min_tour(dist: list[list[int]]) -> int:
    # Wrong on purpose: always step to the cheapest unvisited city.
    n = len(dist)
    visited = [False] * n
    visited[0] = True
    here, total = 0, 0
    for _ in range(n - 1):
        nxt = min((j for j in range(n) if not visited[j]), key=lambda j: dist[here][j])
        total += dist[here][nxt]
        visited[nxt] = True
        here = nxt
    return total + dist[here][0]
