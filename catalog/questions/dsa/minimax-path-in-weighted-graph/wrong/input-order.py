def min_max_path(n: int, edges: list[list[int]], source: int, target: int) -> int:
    # Wrong on purpose: join groups in the order the edges are listed, not by weight.
    parent = list(range(n))

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    worst = 0
    for a, b, w in edges:
        worst = max(worst, w)
        ra, rb = find(a), find(b)
        if ra != rb:
            parent[ra] = rb
        if find(source) == find(target):
            return worst
    return -1
