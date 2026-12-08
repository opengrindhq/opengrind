def island_perimeter(grid: list[list[int]]) -> int:
    # Wrong on purpose: four sides for every land cell, with the sides shared between land cells left in.
    return 4 * sum(sum(row) for row in grid)
