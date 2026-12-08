def rotate_matrix_right(mat: list[list[int]], k: int) -> list[list[int]]:
    # Wrong on purpose: slices by K directly, without reducing K against the width first.
    return [row[-k:] + row[:-k] for row in mat]
