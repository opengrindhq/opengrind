def check_valid(matrix: list[list[int]]) -> bool:
    n = len(matrix)
    for i in range(n):
        row_seen = set()
        col_seen = set()
        for j in range(n):
            r_val = matrix[i][j]
            c_val = matrix[j][i]
            if r_val in row_seen or c_val in col_seen:
                return False
            row_seen.add(r_val)
            col_seen.add(c_val)
    return True
