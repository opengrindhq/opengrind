def regions_by_slashes(grid):
    # Wrong on purpose: the left and right edges of neighbouring cells are never joined.
    n = len(grid)
    TOP, RIGHT, BOTTOM, LEFT = 0, 1, 2, 3
    parent = list(range(4 * n * n))
    count = 4 * n * n

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    def join(a, b):
        nonlocal count
        ra, rb = find(a), find(b)
        if ra != rb:
            parent[ra] = rb
            count -= 1

    def tri(i, j, side):
        return 4 * (i * n + j) + side

    for i in range(n):
        for j in range(n):
            c = grid[i][j]
            if c == "/":
                join(tri(i, j, TOP), tri(i, j, LEFT))
                join(tri(i, j, BOTTOM), tri(i, j, RIGHT))
            elif c == "\\":
                join(tri(i, j, TOP), tri(i, j, RIGHT))
                join(tri(i, j, LEFT), tri(i, j, BOTTOM))
            else:
                join(tri(i, j, TOP), tri(i, j, RIGHT))
                join(tri(i, j, TOP), tri(i, j, BOTTOM))
                join(tri(i, j, TOP), tri(i, j, LEFT))
            if i + 1 < n:
                join(tri(i, j, BOTTOM), tri(i + 1, j, TOP))
    return count
