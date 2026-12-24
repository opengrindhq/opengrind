def closed_island(grid):
    rows, cols = len(grid), len(grid[0])
    seen = set()
    count = 0

    def flood(r0, c0):
        seen.add((r0, c0))
        stack = [(r0, c0)]
        while stack:
            y, x = stack.pop()
            # Land on one of its four sides that has no mark yet is part of the same island.
            joined = [(ny, nx) for ny, nx in ((y - 1, x), (y + 1, x), (y, x - 1), (y, x + 1))
                      if 0 <= ny < rows and 0 <= nx < cols and grid[ny][nx] == 0 and (ny, nx) not in seen]
            seen.update(joined)
            stack.extend(joined)

    # An island that touches the edge is never closed, so mark all of those first.
    for r in range(rows):
        for c in (0, cols - 1):
            if grid[r][c] == 0 and (r, c) not in seen:
                flood(r, c)
    for c in range(cols):
        for r in (0, rows - 1):
            if grid[r][c] == 0 and (r, c) not in seen:
                flood(r, c)

    # Whatever land is still unmarked is closed: one flood per island.
    for r in range(rows):
        for c in range(cols):
            if grid[r][c] == 0 and (r, c) not in seen:
                count += 1
                flood(r, c)
    return count
