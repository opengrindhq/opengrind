def find_missing_and_repeated_values(grid: list[list[int]]) -> list[int]:
    values = sorted(value for row in grid for value in row)
    repeated = 0
    missing = 0
    expected = 1
    for value in values:
        if value == expected:
            expected += 1
        elif value == expected - 1:
            repeated = value
        else:
            missing = expected
            expected = value + 1
    if missing == 0:
        missing = expected
    return [repeated, missing]
