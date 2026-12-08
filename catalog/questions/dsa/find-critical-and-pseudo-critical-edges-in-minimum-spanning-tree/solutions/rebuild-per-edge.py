def find_critical_and_pseudo_critical_edges(n: int, edges: list[list[int]]) -> list[list[int]]:
    order = sorted(range(len(edges)), key=lambda i: edges[i][2])

    def cheapest(skip: int = -1, first: int = -1) -> float:
        # Total weight of a spanning tree that leaves out `skip`, and that starts with `first` if given.
        parent = list(range(n))

        def find(x: int) -> int:
            while parent[x] != x:
                parent[x] = parent[parent[x]]
                x = parent[x]
            return x

        total, used = 0, 0
        if first >= 0:
            a, b, w = edges[first]
            parent[find(a)] = find(b)
            total += w
            used += 1
        for i in order:
            if i == skip or i == first:
                continue
            a, b, w = edges[i]
            ra, rb = find(a), find(b)
            if ra != rb:
                parent[ra] = rb
                total += w
                used += 1
        return total if used == n - 1 else float("inf")

    base = cheapest()
    critical, pseudo = [], []
    for i in range(len(edges)):
        if cheapest(skip=i) > base:
            critical.append(i)
        elif cheapest(first=i) == base:
            pseudo.append(i)
    return [critical, pseudo]
