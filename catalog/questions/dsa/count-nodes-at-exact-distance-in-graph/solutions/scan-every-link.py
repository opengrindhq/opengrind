def count_at_distance(n: int, edges: list[list[int]], queries: list[list[int]]) -> list[int]:
    answers = []
    for s, t in queries:
        dist = [-1] * (n + 1)
        dist[s] = 0
        for d in range(t):
            far = d + 1
            for u, v in edges:
                if dist[u] == d and dist[v] < 0:
                    dist[v] = far
                elif dist[v] == d and dist[u] < 0:
                    dist[u] = far
        answers.append(sum(1 for i in range(1, n + 1) if dist[i] == t))
    return answers
