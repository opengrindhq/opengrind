def min_edge_reversals(n, edges):
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append((v, 1))
        adj[v].append((u, -1))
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
    answer = [0] * n
    answer[0] = base
    # Wrong on purpose: only the neighbours of node 0 are adjusted; deeper nodes just copy their parent's count.
    for y in order[1:]:
        if parent[y] == 0:
            answer[y] = answer[0] + delta[y]
        else:
            answer[y] = answer[parent[y]]
    return answer
