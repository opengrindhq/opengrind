def shortest_bridge(grid):
    # Wrong on purpose: measures between the first land cell of each island only.
    n = len(grid)
    land = [(r, c) for r in range(n) for c in range(n) if grid[r][c] == 1]
    first = land[0]
    island = {first}
    stack = [first]
    while stack:
        r, c = stack.pop()
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < n and 0 <= nc < n and grid[nr][nc] == 1 and (nr, nc) not in island:
                island.add((nr, nc))
                stack.append((nr, nc))
    second = next(cell for cell in land if cell not in island)
    return abs(first[0] - second[0]) + abs(first[1] - second[1]) - 1
