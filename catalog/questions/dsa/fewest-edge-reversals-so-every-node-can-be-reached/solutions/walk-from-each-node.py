def min_edge_reversals(n, edges):
    # Each road is stored at both ends: +1 when walking along it, -1 when walking against it.
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append((v, 1))
        adj[v].append((u, -1))
    answer = [0] * n
    for start in range(n):
        # Walk out from this start, whatever the arrows say, and list the roads that point back at us.
        to_turn = []
        visited = [False] * n
        visited[start] = True
        pending = [start]
        while pending:
            x = pending.pop()
            for y, d in adj[x]:
                if not visited[y]:
                    visited[y] = True
                    pending.append(y)
                    if d == -1:
                        to_turn.append([y, x])
        answer[start] = len(to_turn)
    return answer
