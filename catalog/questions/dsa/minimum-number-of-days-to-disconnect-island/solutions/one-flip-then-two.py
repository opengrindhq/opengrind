def find_islands(grid: list[list[int]]) -> list[list[tuple[int, int]]]:
    unseen = {(r, c) for r, row in enumerate(grid) for c, cell in enumerate(row) if cell == 1}
    islands = []  # the cells of each island
    while unseen:
        cells = [unseen.pop()]
        for y, x in cells:  # the list grows as the walk finds new cells
            near = unseen & {(y - 1, x), (y + 1, x), (y, x - 1), (y, x + 1)}
            unseen -= near
            cells += near
        islands.append(cells)
    return islands


def min_days(grid: list[list[int]]) -> int:
    islands = find_islands(grid)
    if len(islands) != 1:
        return 0
    for r in range(len(grid)):
        for c in range(len(grid[0])):
            if grid[r][c] == 1:
                flipped = [row[:] for row in grid]
                flipped[r][c] = 0
                islands = find_islands(flipped)
                if len(islands) != 1:  # two or more, or none at all
                    return 1
    # The first land cell has at most two land neighbours, so two days always do it.
    return 2
