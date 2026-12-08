def adjacent_mine_counts(grid: list[list[str]]) -> list[list[str]]:
    # Wrong on purpose: only the four sideways and vertical neighbors are checked.
    rows, cols = len(grid), len(grid[0])
    out = []
    for r in range(rows):
        row = []
        for c in range(cols):
            if grid[r][c] == 'x':
                row.append('x')
                continue
            count = 0
            for dr, dc in [(-1, 0), (1, 0), (0, -1), (0, 1)]:
                nr, nc = r + dr, c + dc
                if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] == 'x':
                    count += 1
            row.append(str(count))
        out.append(row)
    return out
