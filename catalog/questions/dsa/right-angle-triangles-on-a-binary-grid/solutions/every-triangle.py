def count_right_triangles(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    total = 0
    for r in range(m):
        for c in range(n):
            if grid[r][c] == 0:
                continue
            row_partners = [i for i in range(n) if i != c and grid[r][i] == 1]
            col_partners = [i for i in range(m) if i != r and grid[i][c] == 1]
            found = 0  # triangles with their right angle at this cell
            for side in row_partners:
                for end in col_partners:
                    found += 1
            total += found
    return total
