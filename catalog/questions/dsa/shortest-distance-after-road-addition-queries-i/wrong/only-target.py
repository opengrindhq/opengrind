def shortest_distance_after_queries(n: int, queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: a new road only updates the city it reaches, not the cities after that city.
    dist = list(range(n))
    answer = []
    for u, v in queries:
        dist[v] = min(dist[v], dist[u] + 1)
        answer.append(dist[n - 1])
    return answer
