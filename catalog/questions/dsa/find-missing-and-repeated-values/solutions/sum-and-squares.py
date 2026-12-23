def find_missing_and_repeated_values(grid: list[list[int]]) -> list[int]:
    size = len(grid) * len(grid)
    total = 0
    squares = 0
    for row in grid:
        for value in row:
            total += value
            squares += value * value
    expected_total = size * (size + 1) // 2
    expected_squares = size * (size + 1) * (2 * size + 1) // 6
    repeated_minus_missing = total - expected_total
    squares_gap = squares - expected_squares  # (repeated - missing) * (repeated + missing)
    repeated_plus_missing = squares_gap // repeated_minus_missing  # always exact
    repeated = (repeated_minus_missing + repeated_plus_missing) // 2
    missing = repeated - repeated_minus_missing
    return [repeated, missing]
