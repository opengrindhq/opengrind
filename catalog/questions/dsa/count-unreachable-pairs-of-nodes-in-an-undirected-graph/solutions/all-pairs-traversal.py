def count_pairs(n: int, edges: list[list[int]]) -> int:
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)

    unreachable = 0
    for start in range(n):
        visited = [False] * n
        visited[start] = True
        stack = [start]
        reachable = 0
        while stack:
            node = stack.pop()
            reachable += 1
            for neighbor in adj[node]:
                if not visited[neighbor]:
                    visited[neighbor] = True
                    stack.append(neighbor)
        missed = n - reachable
        unreachable += missed

    # Each pair was missed twice, once from each of its nodes.
    return unreachable // 2
