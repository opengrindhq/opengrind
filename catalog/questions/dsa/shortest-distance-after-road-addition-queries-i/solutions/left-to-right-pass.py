def shortest_distance_after_queries(n: int, queries: list[list[int]]) -> list[int]:
    unreachable = float("inf")
    roads_from = [[i + 1] for i in range(n - 1)] + [[]]
    answer = []
    for u, v in queries:
        roads_from[u].append(v)
        dist = [0] + [unreachable] * (n - 1)
        for city in range(n - 1):
            # Every road into this city starts at a lower number, so dist[city] is final.
            for target in roads_from[city]:
                steps = dist[city] + 1
                if steps < dist[target]:
                    dist[target] = steps
        answer.append(dist[n - 1])
    return answer
