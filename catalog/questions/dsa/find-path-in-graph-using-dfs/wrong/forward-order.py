def find_path(n: int, edges: list[list[int]], start: int, target: int) -> list[int]:
    # Wrong on purpose: the same walk, but the route is returned from start to target, not reversed.
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    visited = [False] * n
    visited[start] = True
    route = [[start, 0]]
    while route:
        v, tried = route[-1]
        if v == target:
            return [u for u, _ in route]
        if tried < len(adj[v]):
            route[-1][1] += 1
            w = adj[v][tried]
            if not visited[w]:
                visited[w] = True
                route.append([w, 0])
        else:
            route.pop()
    return []
