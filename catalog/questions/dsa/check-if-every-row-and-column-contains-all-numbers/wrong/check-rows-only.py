def check_valid(matrix: list[list[int]]) -> bool:
    # Wrong on purpose: only checks rows, ignoring columns.
    n = len(matrix)
    for row in matrix:
        if len(set(row)) != n:
            return False
    return True
