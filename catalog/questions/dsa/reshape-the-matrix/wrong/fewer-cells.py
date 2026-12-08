def matrix_reshape(mat: list[list[int]], r: int, c: int) -> list[list[int]]:
    # Wrong on purpose: reshapes whenever there are enough cells, and drops the extra ones.
    cells = [x for row in mat for x in row]
    if len(cells) < r * c:
        return mat
    return [cells[i * c:(i + 1) * c] for i in range(r)]
