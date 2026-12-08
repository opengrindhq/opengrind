def adjacent_mine_counts(grid: list[list[str]]) -> list[list[str]]:
    rows, cols = len(grid), len(grid[0])
    out = []
    for r in range(rows):
        row = []
        for c in range(cols):
            if grid[r][c] == 'x':
                row.append('x')
                continue
            count = 0
            for dr in (-1, 0, 1):
                for dc in (-1, 0, 1):
                    nr, nc = r + dr, c + dc
                    if (dr or dc) and 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] == 'x':
                        count += 1
            row.append(str(count))
        out.append(row)
    return out
