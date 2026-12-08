def find_missing_and_repeated_values(grid: list[list[int]]) -> list[int]:
    # Wrong on purpose: a missing value is found only between two neighbours, so one at either end is lost.
    values = sorted(value for row in grid for value in row)
    repeated = 0
    missing = 0
    for x, y in zip(values, values[1:]):
        if x == y:
            repeated = x
        elif y == x + 2:
            missing = x + 1
    return [repeated, missing]
