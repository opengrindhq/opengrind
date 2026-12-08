def find_critical_and_pseudo_critical_edges(n: int, edges: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: only the edges of one cheapest tree are checked for being pseudo-critical.
    order = sorted(range(len(edges)), key=lambda i: edges[i][2])

    def build(skip: int = -1) -> tuple[int, list[int]]:
        parent = list(range(n))

        def find(x: int) -> int:
            while parent[x] != x:
                parent[x] = parent[parent[x]]
                x = parent[x]
            return x

        total, kept = 0, []
        for i in order:
            if i == skip:
                continue
            a, b, w = edges[i]
            ra, rb = find(a), find(b)
            if ra != rb:
                parent[ra] = rb
                total += w
                kept.append(i)
        return total, kept

    base, tree = build()
    critical, pseudo = [], []
    for i in tree:
        total, kept = build(skip=i)
        if len(kept) < n - 1 or total > base:
            critical.append(i)
        else:
            pseudo.append(i)
    return [sorted(critical), sorted(pseudo)]
