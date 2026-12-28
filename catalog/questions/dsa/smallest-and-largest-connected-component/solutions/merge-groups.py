def component_size_range(edges: list[list[int]]) -> list[int]:
    parent: dict[int, int] = {}
    size: dict[int, int] = {}

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    for u, v in edges:
        for end in (u, v):
            if end not in parent:
                parent[end] = end
                size[end] = 1
        ru, rv = find(u), find(v)
        if ru != rv:
            if size[ru] < size[rv]:
                ru, rv = rv, ru
            kept, moved = size[ru], size[rv]
            total = kept + moved
            parent[rv] = ru
            size[ru] = total

    smallest, largest = len(parent), 0  # no group is bigger than all the nodes
    for node, above in parent.items():
        count = size[node]
        if above == node and count >= 2:
            smallest = min(smallest, count)
            largest = max(largest, count)
    return [smallest, largest]
