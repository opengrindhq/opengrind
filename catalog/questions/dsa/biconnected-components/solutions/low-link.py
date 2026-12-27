def count_biconnected(n: int, edges: list[list[int]]) -> int:
    adj = [[] for _ in range(n + 1)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    disc = [0] * (n + 1)
    low = [0] * (n + 1)
    parent = [0] * (n + 1)
    timer = 0
    count = 0
    for s in range(1, n + 1):
        if disc[s] or not adj[s]:
            continue
        stack = [(s, 0)]  # the path down to where we are: each node, and which neighbour comes next
        timer += 1
        disc[s] = low[s] = reach = timer  # reach: the low we just worked out
        while stack:
            u, i = stack[-1]
            if i < len(adj[u]):
                stack[-1] = (u, i + 1)
                v = adj[u][i]
                if disc[v] == 0:
                    parent[v] = u
                    stack.append((v, 0))
                    timer += 1
                    disc[v] = low[v] = reach = timer
                elif v != parent[u]:
                    low[u] = reach = min(low[u], disc[v])
            else:
                stack.pop()
                if stack:
                    p = stack[-1][0]
                    if low[u] >= disc[p]:
                        count += 1
                    low[p] = reach = min(low[p], low[u])
    return count
