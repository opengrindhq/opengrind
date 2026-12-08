def power_grid_maintenance(c, connections, queries):
    # Wrong on purpose: answers with each grid's smallest station, even when that station is offline.
    parent = list(range(c + 1))

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    for a, b in connections:
        ra, rb = find(a), find(b)
        if ra != rb:
            parent[ra] = rb
    smallest = {}
    for s in range(1, c + 1):
        smallest.setdefault(find(s), s)
    online = [True] * (c + 1)
    out = []
    for t, x in queries:
        if t == 2:
            online[x] = False
        elif online[x]:
            out.append(x)
        else:
            out.append(smallest[find(x)])
    return out
