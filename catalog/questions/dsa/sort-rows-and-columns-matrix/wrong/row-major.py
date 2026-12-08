def sort_matrix(mat: list[list[int]]) -> list[int]:
    # Wrong on purpose: read the rows in order and never merge them.
    return [value for row in mat for value in row]
