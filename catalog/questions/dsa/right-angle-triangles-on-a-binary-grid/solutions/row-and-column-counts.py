def count_right_triangles(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    row_count = [0] * m
    col_count = [0] * n
    for r in range(m):
        for c in range(n):
            row_count[r] += grid[r][c]
            col_count[c] += grid[r][c]
    total = 0
    for r in range(m):
        for c in range(n):
            if grid[r][c] == 1:
                # Leave out the corner itself, then pair every row partner with every column partner.
                row_partners = row_count[r] - 1
                col_partners = col_count[c] - 1
                made = row_partners * col_partners
                total += made
    return total
