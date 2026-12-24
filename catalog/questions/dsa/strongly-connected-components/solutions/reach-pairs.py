def count_strong_components(n: int, edges: list[list[int]]) -> int:
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)

    def reachable_from(start: int) -> list[bool]:
        seen = [False] * n
        seen[start] = True
        stack = [start]
        while stack:
            v = stack.pop()
            for to in adj[v]:
                if not seen[to]:
                    seen[to] = True
                    stack.append(to)
        return seen

    reach = [reachable_from(v) for v in range(n)]
    group = [-1] * n
    count = 0
    for v in range(n):
        if group[v] != -1:
            continue
        count += 1
        members = []
        for u in range(n):
            if group[u] == -1 and reach[v][u] and reach[u][v]:
                group[u] = count
                members.append(u)
    return count
