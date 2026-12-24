def island_perimeter(grid: list[list[int]]) -> int:
    cells = [(r, c) for r in range(len(grid)) for c in range(len(grid[0])) if grid[r][c] == 1]
    touching = 0
    for i in range(len(cells) - 1):
        for j in range(i + 1, len(cells)):
            (r1, c1), (r2, c2) = cells[i], cells[j]
            if abs(r1 - r2) + abs(c1 - c2) == 1:
                touching += 1
    # Each touching pair hides two sides from the outline.
    return 4 * len(cells) - 2 * touching
