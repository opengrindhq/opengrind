def lucky_numbers(matrix: list[list[int]]) -> list[int]:
    # Wrong on purpose: returns each column's largest value and never looks at the rows.
    m, n = len(matrix), len(matrix[0])
    return [max(matrix[i][j] for i in range(m)) for j in range(n)]
