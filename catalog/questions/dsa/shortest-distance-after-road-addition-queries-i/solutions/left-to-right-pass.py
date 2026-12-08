def shortest_distance_after_queries(n: int, queries: list[list[int]]) -> list[int]:
    # Every road goes to a higher-numbered city, so one pass in city order settles every distance.
    roads_from = [[i + 1] for i in range(n - 1)] + [[]]
    answer = []
    for u, v in queries:
        roads_from[u].append(v)
        dist = [0] + [n] * (n - 1)
        for city in range(n - 1):
            for nxt in roads_from[city]:
                if dist[city] + 1 < dist[nxt]:
                    dist[nxt] = dist[city] + 1
        answer.append(dist[n - 1])
    return answer
