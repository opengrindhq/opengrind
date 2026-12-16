def num_islands(grid):
    # Wrong on purpose: land that touches at a corner joins the same island.
    rows, cols = len(grid), len(grid[0])
    seen = set()
    count = 0
    for r in range(rows):
        for c in range(cols):
            if grid[r][c] != "1" or (r, c) in seen:
                continue
            count += 1
            seen.add((r, c))
            stack = [(r, c)]
            while stack:
                y, x = stack.pop()
                joined = [(ny, nx) for ny in (y - 1, y, y + 1) for nx in (x - 1, x, x + 1)
                          if 0 <= ny < rows and 0 <= nx < cols and grid[ny][nx] == "1" and (ny, nx) not in seen]
                seen.update(joined)
                stack.extend(joined)
    return count
