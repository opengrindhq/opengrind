def power_grid_maintenance(c: int, connections: list[list[int]], queries: list[list[int]]) -> list[int]:
    parent = list(range(c + 1))

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    for a, b in connections:
        ra, rb = find(a), find(b)
        if ra != rb:
            parent[ra] = rb
    members = [[] for _ in range(c + 1)]
    for s in range(1, c + 1):
        root = find(s)
        members[root].append(s)
    ptr = [0] * (c + 1)
    online = [True] * (c + 1)
    out = []
    for t, x in queries:
        if t == 2:
            online[x] = False
            continue
        if online[x]:
            out.append(x)
            continue
        r = find(x)
        group = members[r]
        while ptr[r] < len(group) and not online[group[ptr[r]]]:
            ptr[r] += 1
        answer = group[ptr[r]] if ptr[r] < len(group) else -1
        out.append(answer)
    return out
