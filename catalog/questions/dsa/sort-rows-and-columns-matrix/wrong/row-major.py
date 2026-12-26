def sort_matrix(mat: list[list[int]]) -> list[int]:
    # Wrong on purpose: read the rows one after another and never sort.
    return [value for row in mat for value in row]
