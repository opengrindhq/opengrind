from collections import deque


def count_connected_groups(n, edges):
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u - 1].append(v - 1)
        adj[v - 1].append(u - 1)
    # dist[a][b]: the number of roads between cities a and b.
    dist = []
    for s in range(n):
        d = [-1] * n
        d[s] = 0
        queue = deque([s])
        while queue:
            x = queue.popleft()
            for y in adj[x]:
                if d[y] < 0:
                    d[y] = d[x] + 1
                    queue.append(y)
        dist.append(d)
    pairs = [(u - 1, v - 1) for u, v in edges]
    answer = [0] * (n - 1)
    for mask in range(1, 1 << n):
        members = [i for i in range(n) if (mask >> i) & 1]
        size = len(members)
        if size < 2:
            continue
        # A group of cities is connected in a tree exactly when it keeps size - 1 roads.
        inside = sum(1 for u, v in pairs if (mask >> u) & 1 and (mask >> v) & 1)
        if inside != size - 1:
            continue
        spread = max(dist[a][b] for a in members for b in members)
        answer[spread - 1] += 1
    return answer
