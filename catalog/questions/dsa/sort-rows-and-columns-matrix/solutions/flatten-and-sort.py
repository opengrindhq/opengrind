def sort_matrix(mat: list[list[int]]) -> list[int]:
    return sorted(value for row in mat for value in row)
