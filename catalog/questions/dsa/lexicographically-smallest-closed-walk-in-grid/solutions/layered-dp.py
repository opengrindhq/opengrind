def smallest_closed_walk(grid: list[list[int]], start_row: int, start_col: int, k: int) -> str:
    n, m = len(grid), len(grid[0])
    moves = [("D", 1, 0), ("L", 0, -1), ("R", 0, 1), ("U", -1, 0)]
    # can[left][r][c]: from (r, c), some walk of exactly `left` steps ends on the start.
    can = [[[False] * m for _ in range(n)] for _ in range(k + 1)]
    can[0][start_row][start_col] = True
    for left in range(1, k + 1):
        for r in range(n):
            for c in range(m):
                if grid[r][c] == 1:
                    continue
                for _, dr, dc in moves:
                    if 0 <= r + dr < n and 0 <= c + dc < m and can[left - 1][r + dr][c + dc]:
                        can[left][r][c] = True
                        break
    if not can[k][start_row][start_col]:
        return ""
    r, c = start_row, start_col
    out = []
    for left in range(k - 1, -1, -1):  # the steps left once this move is made
        for letter, dr, dc in moves:
            nr, nc = r + dr, c + dc
            if 0 <= nr < n and 0 <= nc < m and can[left][nr][nc]:
                out.append(letter)
                r, c = nr, nc
                break
    return "".join(out)
