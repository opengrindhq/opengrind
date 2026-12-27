def adjacent_mine_counts(grid: list[list[str]]) -> list[list[str]]:
    rows, cols = len(grid), len(grid[0])
    out = [[''] * cols for _ in range(rows)]
    for r in range(rows):
        for c in range(cols):
            if grid[r][c] == 'x':
                out[r][c] = 'x'
                continue
            touching = [(r + dr, c + dc) for dr in (-1, 0, 1) for dc in (-1, 0, 1)
                        if (dr or dc) and 0 <= r + dr < rows and 0 <= c + dc < cols]
            count = 0
            for nr, nc in touching:
                if grid[nr][nc] == 'x':
                    count += 1
            out[r][c] = str(count)
    return out
