def find_missing_and_repeated_values(grid: list[list[int]]) -> list[int]:
    # Wrong on purpose: the count for the largest value is never checked.
    size = len(grid) * len(grid)
    counts = [0] * (size + 1)
    for row in grid:
        for value in row:
            counts[value] += 1
    repeated = 0
    missing = 0
    for value in range(1, size):
        if counts[value] == 2:
            repeated = value
        elif counts[value] == 0:
            missing = value
    return [repeated, missing]
