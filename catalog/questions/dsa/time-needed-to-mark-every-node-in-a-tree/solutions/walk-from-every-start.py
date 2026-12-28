from collections import deque


def time_taken(edges: list[list[int]]) -> list[int]:
    n = len(edges) + 1
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    # Stepping into a node costs one step if its number is odd and two if it is even.
    cost = [1 if v % 2 else 2 for v in range(n)]
    times = []
    for start in range(n):
        marked = [-1] * n
        marked[start] = 0
        queue = deque([start])
        last = 0
        while queue:
            v = queue.popleft()
            last = max(last, marked[v])
            for w in adj[v]:
                if marked[w] < 0:
                    marked[w] = marked[v] + cost[w]
                    queue.append(w)
        times.append(last)
    return times
