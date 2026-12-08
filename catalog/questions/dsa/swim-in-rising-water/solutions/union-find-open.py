def swim_in_water(grid: list[list[int]]) -> int:
    n = len(grid)
    # Heights are 0 to n*n - 1, each once, so the cell at each height can be found directly.
    where = [0] * (n * n)
    for r in range(n):
        for c in range(n):
            where[grid[r][c]] = r * n + c
    parent = list(range(n * n))

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    opened = [False] * (n * n)
    goal = n * n - 1
    for t in range(n * n):
        cell = where[t]
        r, c = divmod(cell, n)
        opened[cell] = True
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < n and 0 <= nc < n and opened[nr * n + nc]:
                parent[find(cell)] = find(nr * n + nc)
        if find(0) == find(goal):
            return t
    return -1
