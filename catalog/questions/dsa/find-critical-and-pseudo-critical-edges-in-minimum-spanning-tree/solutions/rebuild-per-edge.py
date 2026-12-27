def find_critical_and_pseudo_critical_edges(n: int, edges: list[list[int]]) -> list[list[int]]:
    order = sorted(range(len(edges)), key=lambda i: edges[i][2])

    def cheapest(skip: int = -1, first: int = -1) -> list[list[int]]:
        # The edges of a cheapest tree that leaves out `skip`, and that starts with `first` if given.
        parent = list(range(n))

        def find(x: int) -> int:
            while parent[x] != x:
                parent[x] = parent[parent[x]]
                x = parent[x]
            return x

        kept = []
        if first >= 0:
            parent[find(edges[first][0])] = find(edges[first][1])
            kept.append(edges[first])
        for i in order:
            if i == skip or i == first:
                continue
            ra, rb = find(edges[i][0]), find(edges[i][1])
            if ra != rb:
                parent[ra] = rb
                kept.append(edges[i])
        return kept

    def weight(tree: list[list[int]]) -> float:
        # Fewer than n - 1 edges can't connect every vertex, so that is no tree at all.
        if len(tree) < n - 1:
            return float("inf")
        return sum(edge[2] for edge in tree)

    base = weight(cheapest())
    critical, pseudo = [], []
    for i in range(len(edges)):
        without = cheapest(skip=i)
        weight_without = weight(without)
        if weight_without > base:
            critical.append(i)
            continue
        forced = cheapest(first=i)
        weight_forced = weight(forced)
        if weight_forced == base:
            pseudo.append(i)
    return [critical, pseudo]
