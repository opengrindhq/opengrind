from collections import deque


def sum_of_distances_in_tree(n: int, edges: list[list[int]]) -> list[int]:
    adj: list[list[int]] = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    answer = []
    for start in range(n):
        dist = [-1] * n
        dist[start] = 0
        queue = deque([start])
        total = 0
        while queue:
            u = queue.popleft()
            total += dist[u]
            for v in adj[u]:
                if dist[v] < 0:
                    dist[v] = dist[u] + 1
                    queue.append(v)
        answer.append(total)
    return answer
