def common_element(matrix: list[list[int]]) -> int:
    rows = len(matrix)
    counts: dict[int, int] = {}
    for row in matrix:
        for value in set(row):
            counts[value] = counts.get(value, 0) + 1
            if counts[value] == rows:
                return value
    return -1
