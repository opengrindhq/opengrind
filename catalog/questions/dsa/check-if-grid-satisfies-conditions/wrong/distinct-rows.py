def satisfies_conditions(grid: list[list[int]]) -> bool:
    # Wrong on purpose: demands that every value in a row is different, not just neighbours.
    for i in range(len(grid) - 1):
        if grid[i] != grid[i + 1]:
            return False
    return all(len(set(row)) == len(row) for row in grid)
