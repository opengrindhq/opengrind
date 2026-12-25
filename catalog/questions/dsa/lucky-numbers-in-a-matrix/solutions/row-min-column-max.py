def lucky_numbers(matrix: list[list[int]]) -> list[int]:
    m, n = len(matrix), len(matrix[0])
    # One number for each row: its smallest value.
    row_min = []
    for i in range(m):
        smallest = min(matrix[i])
        row_min.append(smallest)
    # One number for each column: its largest value.
    col_max = []
    for j in range(n):
        largest = max(matrix[i][j] for i in range(m))
        col_max.append(largest)
    # A cell is lucky when it is both of its two numbers.
    result = []
    for i in range(m):
        for j in range(n):
            value = matrix[i][j]
            row_low, col_high = row_min[i], col_max[j]
            if value == row_low and value == col_high:
                result.append(value)
    return result
