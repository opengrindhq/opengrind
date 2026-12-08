def mst_weight(n: int, edges: list[list[int]]) -> int:
    adj = [[] for _ in range(n)]
    for u, v, w in edges:
        adj[u].append((v, w))
        adj[v].append((u, w))
    seen = [False] * n
    seen[0] = True
    queue = [0]
    head = 0
    total = 0
    while head < len(queue):
        u = queue[head]
        head += 1
        for v, w in adj[u]:
            if not seen[v]:
                seen[v] = True
                total += w
                queue.append(v)
    return total
