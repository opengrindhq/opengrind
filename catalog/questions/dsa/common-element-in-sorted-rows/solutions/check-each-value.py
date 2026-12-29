def common_element(matrix: list[list[int]]) -> int:
    for c, value in enumerate(matrix[0]):
        in_every = True
        for r in range(1, len(matrix)):
            found = value in matrix[r]
            if not found:
                in_every = False
                break
        if in_every:
            return value
    return -1
