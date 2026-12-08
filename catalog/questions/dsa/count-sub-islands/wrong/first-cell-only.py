def count_sub_islands(grid1: list[list[int]], grid2: list[list[int]]) -> int:
    m, n = len(grid2), len(grid2[0])
    seen = [[False] * n for _ in range(m)]
    count = 0
    for r in range(m):
        for c in range(n):
            if grid2[r][c] == 0 or seen[r][c]:
                continue
            # Only the cell where the walk starts is checked against the first grid.
            if grid1[r][c] == 1:
                count += 1
            seen[r][c] = True
            stack = [(r, c)]
            while stack:
                y, x = stack.pop()
                for ny, nx in ((y + 1, x), (y - 1, x), (y, x + 1), (y, x - 1)):
                    if 0 <= ny < m and 0 <= nx < n and grid2[ny][nx] == 1 and not seen[ny][nx]:
                        seen[ny][nx] = True
                        stack.append((ny, nx))
    return count
