def matrix_sum_queries(n: int, queries: list[list[int]]) -> int:
    grid = [[0] * n for _ in range(n)]
    for kind, index, value in queries:
        if kind == 0:
            for c in range(n):
                grid[index][c] = value
        else:
            for r in range(n):
                grid[r][index] = value
    total = 0
    for row in grid:
        total += sum(row)
    return total
