def find_path(n: int, edges: list[list[int]], start: int, target: int) -> list[int]:
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    visited = [False] * n
    visited[start] = True
    # Each entry: a vertex on the route, and how many of its neighbours have been tried.
    route = [[start, 0]]
    while route:
        v, tried = route[-1]
        if v == target:
            return [u for u, _ in reversed(route)]
        if tried < len(adj[v]):
            route[-1][1] += 1
            w = adj[v][tried]
            if not visited[w]:
                visited[w] = True
                route.append([w, 0])
        else:
            route.pop()
    return []
