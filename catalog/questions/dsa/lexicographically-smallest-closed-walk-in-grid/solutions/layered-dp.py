def smallest_closed_walk(grid: list[list[int]], start_row: int, start_col: int, k: int) -> str:
    n, m = len(grid), len(grid[0])
    moves = [("D", 1, 0), ("L", 0, -1), ("R", 0, 1), ("U", -1, 0)]
    # can[t][r][c]: at (r, c) after t steps, the walk can still return to the start in the k - t steps left.
    can = [[[False] * m for _ in range(n)] for _ in range(k + 1)]
    can[k][start_row][start_col] = True
    for t in range(k - 1, -1, -1):
        for r in range(n):
            for c in range(m):
                if grid[r][c] == 1:
                    continue
                for _, dr, dc in moves:
                    nr, nc = r + dr, c + dc
                    if 0 <= nr < n and 0 <= nc < m and can[t + 1][nr][nc]:
                        can[t][r][c] = True
                        break
    if not can[0][start_row][start_col]:
        return ""
    r, c = start_row, start_col
    out = []
    for t in range(k):
        for letter, dr, dc in moves:
            nr, nc = r + dr, c + dc
            if 0 <= nr < n and 0 <= nc < m and can[t + 1][nr][nc]:
                out.append(letter)
                r, c = nr, nc
                break
    return "".join(out)
