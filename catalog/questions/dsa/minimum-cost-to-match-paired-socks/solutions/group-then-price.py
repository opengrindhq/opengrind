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

    groups = {}
    for i in range(n):
        paint = groups.setdefault(find(i), {})
        paint[colors[i]] = paint.get(colors[i], 0) + costs[i]

    total = 0
    for paint in groups.values():
        total += sum(paint.values()) - max(paint.values())
    return total
