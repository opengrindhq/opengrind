def largest_tree_root(parent: list[int]) -> int:
    n = len(parent)
    root = [-1] * n
    for start in range(n):
        x = start
        while root[x] == -1 and parent[x] != -1:
            x = parent[x]
        if root[x] == -1:
            root[x] = x
        r = root[x]
        y = start
        while root[y] == -1:
            root[y] = r
            y = parent[y]
    size = [0] * n
    for x in range(n):
        size[root[x]] += 1
    best = -1
    for x in range(n):
        if parent[x] == -1 and (best == -1 or size[x] > size[best]):
            best = x
    return best
