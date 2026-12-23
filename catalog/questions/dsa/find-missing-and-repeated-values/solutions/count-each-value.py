def find_missing_and_repeated_values(grid: list[list[int]]) -> list[int]:
    size = len(grid) * len(grid)
    counts = [0] * (size + 1)  # counts[0] is never used
    for row in grid:
        for value in row:
            counts[value] += 1
    repeated = 0
    missing = 0
    for value in range(1, size + 1):
        if counts[value] == 2:
            repeated = value
        elif counts[value] == 0:
            missing = value
    return [repeated, missing]
