def count_pairs_by_distance(n, x, y):
    adj = [[] for _ in range(n + 1)]
    for i in range(1, n):
        adj[i].append(i + 1)
        adj[i + 1].append(i)
    adj[x].append(y)
    adj[y].append(x)
    result = [0] * n
    for s in range(1, n + 1):
        dist = [-1] * (n + 1)
        dist[s] = 0
        queue = [s]
        for u in queue:
            for w in adj[u]:
                if dist[w] < 0:
                    dist[w] = dist[u] + 1
                    queue.append(w)
        for t in range(1, n + 1):
            if dist[t] > 0:
                result[dist[t] - 1] += 1
    return result
