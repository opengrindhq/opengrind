def min_repaint_cost(colors: list[int], costs: list[int], pairs: list[list[int]]) -> int:
    # Wrong on purpose: keep the color that appears on the most socks, ignoring what repainting costs.
    n = len(colors)
    parent = list(range(n))

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    for a, b in pairs:
        parent[find(a)] = find(b)

    members = {}
    for i in range(n):
        members.setdefault(find(i), []).append(i)

    total = 0
    for group in members.values():
        counts = {}
        for i in group:
            counts[colors[i]] = counts.get(colors[i], 0) + 1
        keep = max(counts, key=lambda c: counts[c])
        total += sum(costs[i] for i in group if colors[i] != keep)
    return total
