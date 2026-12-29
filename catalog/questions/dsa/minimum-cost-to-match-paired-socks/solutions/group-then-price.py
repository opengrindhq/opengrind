def min_repaint_cost(colors: list[int], costs: list[int], pairs: list[list[int]]) -> int:
    n = len(colors)
    parent = list(range(n))

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    for a, b in pairs:
        ra, rb = find(a), find(b)
        if ra != rb:
            parent[ra] = rb

    groups = {}  # root -> {color: what keeping that color saves}
    for i in range(n):
        root = find(i)
        color = colors[i]
        tally = groups.setdefault(root, {})
        saved = tally.get(color, 0) + costs[i]
        tally[color] = saved

    total = 0
    for savings in groups.values():
        whole = sum(savings.values())
        kept = max(savings.values())
        repaint = whole - kept
        total += repaint
    return total
