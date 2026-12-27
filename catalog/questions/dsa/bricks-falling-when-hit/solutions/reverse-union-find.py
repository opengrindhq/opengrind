def hit_bricks(grid: list[list[int]], hits: list[list[int]]) -> list[int]:
    rows, cols = len(grid), len(grid[0])
    roof = rows * cols  # stands in for the whole top row
    parent = list(range(roof + 1))
    size = [1] * (roof + 1)

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    def join(a: int, b: int) -> None:
        a, b = find(a), find(b)
        if a != b:
            if size[a] < size[b]:
                a, b = b, a
            parent[b] = a
            size[a] += size[b]

    # Take out every hit brick first, then join what remains into groups.
    board = [row[:] for row in grid]
    for r, c in hits:
        board[r][c] = 0
    for r in range(rows):
        for c in range(cols):
            if board[r][c] == 1:
                cell = r * cols + c
                if r == 0:
                    join(cell, roof)
                if r > 0 and board[r - 1][c] == 1:
                    join(cell, cell - cols)
                if c > 0 and board[r][c - 1] == 1:
                    join(cell, cell - 1)

    # Put the hit bricks back in reverse order. The roof group's growth, less the restored brick, is what fell.
    result = [0] * len(hits)
    after = size[find(roof)]
    for i in range(len(hits) - 1, -1, -1):
        r, c = hits[i]
        if grid[r][c] == 0:
            continue
        before = after
        board[r][c] = 1
        cell = r * cols + c
        if r == 0:
            join(cell, roof)
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols and board[nr][nc] == 1:
                join(cell, nr * cols + nc)
        after = size[find(roof)]
        result[i] = max(0, after - before - 1)
    return result
