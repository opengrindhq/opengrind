def shortest_distances(vertices: int, edges: list[list[int]], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: each edge is stored in one direction only.
    INF = 10**18
    n = vertices
    dist = [[INF] * (n + 1) for _ in range(n + 1)]
    for i in range(1, n + 1):
        dist[i][i] = 0
    for u, v, w in edges:
        if w < dist[u][v]:
            dist[u][v] = w
    for k in range(1, n + 1):
        row_k = dist[k]
        for i in range(1, n + 1):
            dik = dist[i][k]
            if dik == INF:
                continue
            row_i = dist[i]
            for j in range(1, n + 1):
                if dik + row_k[j] < row_i[j]:
                    row_i[j] = dik + row_k[j]
    answers = []
    for u, v in queries:
        d = dist[u][v]
        answers.append(d if d < INF else -1)
    return answers
