def count_sub_islands(grid1: list[list[int]], grid2: list[list[int]]) -> int:
    m, n = len(grid2), len(grid2[0])
    seen = [[False] * n for _ in range(m)]
    count = 0
    for r in range(m):
        for c in range(n):
            fresh = grid2[r][c] == 1 and not seen[r][c]
            if not fresh:
                continue
            # Walk the whole island with an explicit stack, so long islands don't exhaust the call stack.
            is_sub = True
            seen[r][c] = True
            stack = [(r, c)]
            while stack:
                y, x = stack.pop()
                if grid1[y][x] == 0:
                    is_sub = False  # keep walking: the rest of the island still has to be marked
                for ny, nx in ((y + 1, x), (y - 1, x), (y, x + 1), (y, x - 1)):
                    if 0 <= ny < m and 0 <= nx < n and grid2[ny][nx] == 1 and not seen[ny][nx]:
                        seen[ny][nx] = True
                        stack.append((ny, nx))
            if is_sub:
                count += 1
    return count
