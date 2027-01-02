def min_edge_reversals(n, edges):
    # Each road is stored at both ends: +1 when walking along it, -1 when walking against it.
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append((v, 1))
        adj[v].append((u, -1))
    # Walk the tree from node 0 and count the roads that point toward it.
    parent = [-1] * n
    delta = [0] * n
    visited = [False] * n
    visited[0] = True
    order = [0]
    base = 0
    i = 0
    while i < len(order):
        x = order[i]
        i += 1
        for y, d in adj[x]:
            if not visited[y]:
                visited[y] = True
                parent[y] = x
                delta[y] = d
                order.append(y)
                if d == -1:
                    base += 1
    # Moving the start across one road changes the count by exactly one.
    answer = [0] * n
    answer[0] = base
    for child in order[1:]:
        p = parent[child]
        answer[child] = answer[p] + delta[child]
    return answer
