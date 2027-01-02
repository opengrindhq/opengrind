def count_distinct_types(n: int, roads: list[list[int]], types: list[int], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: the climbs stop when they reach the same city, so the meeting city's type is never counted.
    adj = [[] for _ in range(n)]
    for x, y in roads:
        adj[x].append(y)
        adj[y].append(x)
    parent = [0] * n
    depth = [0] * n
    seen = [False] * n
    seen[0] = True
    order = [0]
    for v in order:
        for w in adj[v]:
            if not seen[w]:
                seen[w] = True
                parent[w] = v
                depth[w] = depth[v] + 1
                order.append(w)
    answer = []
    for u, v in queries:
        found = set()
        a, b = u, v
        while depth[a] > depth[b]:
            found.add(types[a])
            a = parent[a]
        while depth[b] > depth[a]:
            found.add(types[b])
            b = parent[b]
        while a != b:
            found.add(types[a])
            found.add(types[b])
            a = parent[a]
            b = parent[b]
        answer.append(len(found))
    return answer
