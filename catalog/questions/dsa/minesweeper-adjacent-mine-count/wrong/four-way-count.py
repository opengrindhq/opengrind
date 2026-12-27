def adjacent_mine_counts(grid: list[list[str]]) -> list[list[str]]:
    # Wrong on purpose: only the four sideways and vertical neighbors are checked.
    rows, cols = len(grid), len(grid[0])
    out = [[''] * cols for _ in range(rows)]
    for r in range(rows):
        for c in range(cols):
            if grid[r][c] == 'x':
                out[r][c] = 'x'
                continue
            count = 0
            for dr, dc in [(-1, 0), (1, 0), (0, -1), (0, 1)]:
                nr, nc = r + dr, c + dc
                if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] == 'x':
                    count += 1
            out[r][c] = str(count)
    return out
