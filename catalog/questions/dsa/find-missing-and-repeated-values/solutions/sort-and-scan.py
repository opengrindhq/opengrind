def find_missing_and_repeated_values(grid: list[list[int]]) -> list[int]:
    values = sorted(value for row in grid for value in row)
    repeated = 0
    missing = 0
    expected = 1  # the smallest number not yet accounted for
    for i, value in enumerate(values):
        if value == expected:
            expected += 1
        elif value == expected - 1:  # the number just met, again
            repeated = value
        else:  # the values jumped past expected, so it never comes
            missing = expected
            expected = value + 1
    if missing == 0:  # nothing was skipped, so the largest number is missing
        missing = expected
    return [repeated, missing]
