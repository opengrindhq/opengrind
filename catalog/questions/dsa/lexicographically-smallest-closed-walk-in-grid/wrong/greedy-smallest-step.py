def smallest_closed_walk(grid: list[list[int]], start_row: int, start_col: int, k: int) -> str:
    # Wrong on purpose: always take the smallest free step, then check whether the walk ended on the start.
    n, m = len(grid), len(grid[0])
    r, c = start_row, start_col
    out = []
    for _ in range(k):
        for letter, dr, dc in [("D", 1, 0), ("L", 0, -1), ("R", 0, 1), ("U", -1, 0)]:
            nr, nc = r + dr, c + dc
            if 0 <= nr < n and 0 <= nc < m and grid[nr][nc] == 0:
                out.append(letter)
                r, c = nr, nc
                break
        else:
            return ""
    if (r, c) == (start_row, start_col):
        return "".join(out)
    return ""
