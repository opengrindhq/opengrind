def shortest_distance_after_queries(n, queries):
    # into[city] lists the cities that have a new road ending at that city.
    into = [[] for _ in range(n)]
    answer = []
    for u, v in queries:
        into[v].append(u)
        dist = [0] * n
        for city in range(1, n):
            best = dist[city - 1] + 1
            for start in into[city]:
                best = min(best, dist[start] + 1)
            dist[city] = best
        answer.append(dist[n - 1])
    return answer
