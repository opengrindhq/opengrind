def count_pairs(n: int, edges: list[list[int]]) -> int:
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)

    unreachable = 0
    for i in range(n):
        visited = [False] * n
        visited[i] = True
        stack = [i]
        reachable = 0
        while stack:
            u = stack.pop()
            reachable += 1
            for v in adj[u]:
                if not visited[v]:
                    visited[v] = True
                    stack.append(v)
        unreachable += n - reachable

    return unreachable // 2
