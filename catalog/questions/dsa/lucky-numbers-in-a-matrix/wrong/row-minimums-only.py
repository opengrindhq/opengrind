def lucky_numbers(matrix: list[list[int]]) -> list[int]:
    # Wrong on purpose: returns each row's smallest value and never looks at the columns.
    return [min(row) for row in matrix]
