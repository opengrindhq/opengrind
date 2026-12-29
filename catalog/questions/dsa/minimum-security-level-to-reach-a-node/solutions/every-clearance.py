def min_security_level(n: int, edges: list[list[int]], u: int, v: int) -> int:
    adj = [[] for _ in range(n)]
    for a, b, level in edges:
        adj[a].append((b, level))

    def reach(limit: int) -> list[int]:
        seen = {u}
        queue = [u]
        for x in queue:
            for y, level in adj[x]:
                if level < limit and y not in seen:
                    seen.add(y)
                    queue.append(y)
        return queue

    highest = max(edge[2] for edge in edges)
    clearance = 0
    while clearance <= highest + 1:
        reached = reach(clearance)
        if v in reached:
            return clearance
        clearance += 1
    return -1
