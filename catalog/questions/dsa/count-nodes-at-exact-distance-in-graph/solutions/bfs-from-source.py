from collections import deque


def count_at_distance(n: int, edges: list[list[int]], queries: list[list[int]]) -> list[int]:
    adj = [[] for _ in range(n + 1)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    answers = []
    for s, t in queries:
        dist = [-1] * (n + 1)
        dist[s] = 0
        queue = deque([s])
        while queue:
            u = queue.popleft()
            far = dist[u] + 1
            for w in adj[u]:
                if dist[w] < 0:
                    dist[w] = far
                    queue.append(w)
        answers.append(sum(1 for i in range(1, n + 1) if dist[i] == t))
    return answers
