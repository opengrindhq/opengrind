def flip_queries(m: int, n: int, queries: list[list[int]]) -> list[int]:
    # Row 0 and column 0 are unused, so an index from a query is an index here.
    grid = [[0] * (n + 1) for _ in range(m + 1)]
    out = []
    for kind, axis, idx in queries:
        if kind == 1:
            if axis == 0:
                for c in range(1, n + 1):
                    grid[idx][c] ^= 1
            else:
                for r in range(1, m + 1):
                    grid[r][idx] ^= 1
        elif axis == 0:
            zeros = sum(grid[idx][c] == 0 for c in range(1, n + 1))
            out.append(zeros)
        else:
            zeros = sum(grid[r][idx] == 0 for r in range(1, m + 1))
            out.append(zeros)
    return out
