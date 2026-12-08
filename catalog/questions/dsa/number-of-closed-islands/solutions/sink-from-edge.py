def closed_island(grid):
    rows, cols = len(grid), len(grid[0])
    seen = [[False] * cols for _ in range(rows)]

    def flood(r0, c0):
        seen[r0][c0] = True
        stack = [(r0, c0)]
        while stack:
            r, c = stack.pop()
            for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
                if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] == 0 and not seen[nr][nc]:
                    seen[nr][nc] = True
                    stack.append((nr, nc))

    # Land that touches the edge is never closed, so mark all of it first.
    for r in range(rows):
        for c in (0, cols - 1):
            if grid[r][c] == 0 and not seen[r][c]:
                flood(r, c)
    for c in range(cols):
        for r in (0, rows - 1):
            if grid[r][c] == 0 and not seen[r][c]:
                flood(r, c)

    # Whatever land is still unmarked is closed: one flood per island.
    count = 0
    for r in range(rows):
        for c in range(cols):
            if grid[r][c] == 0 and not seen[r][c]:
                flood(r, c)
                count += 1
    return count
