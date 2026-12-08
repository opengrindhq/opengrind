def component_size_range(edges: list[list[int]]) -> list[int]:
    # Wrong on purpose: single-node components are kept in the minimum and maximum.
    parent: dict[int, int] = {}
    size: dict[int, int] = {}

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    for u, v in edges:
        for w in (u, v):
            if w not in parent:
                parent[w] = w
                size[w] = 1
        ru, rv = find(u), find(v)
        if ru != rv:
            if size[ru] < size[rv]:
                ru, rv = rv, ru
            parent[rv] = ru
            size[ru] += size[rv]

    sizes = [size[r] for r in parent if parent[r] == r]
    return [min(sizes), max(sizes)]
