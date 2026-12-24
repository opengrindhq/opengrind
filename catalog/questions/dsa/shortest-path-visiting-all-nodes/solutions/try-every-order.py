from itertools import permutations


def shortest_path_length(graph: list[list[int]]) -> int:
    n = len(graph)
    inf = float("inf")
    # Shortest distance between every pair of nodes, found by Floyd-Warshall.
    dist = [[inf] * n for _ in range(n)]
    for i in range(n):
        dist[i][i] = 0
        for j in graph[i]:
            dist[i][j] = 1
    for k in range(n):
        for i in range(n):
            for j in range(n):
                if dist[i][k] + dist[k][j] < dist[i][j]:
                    dist[i][j] = dist[i][k] + dist[k][j]
    # Try every order of first visits; the walk between consecutive nodes follows shortest paths.
    best = inf
    for order in permutations(range(n)):
        legs = [dist[order[i]][order[i + 1]] for i in range(n - 1)]
        total = sum(legs)
        best = min(best, total)
    return int(best)
