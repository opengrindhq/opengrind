def common_element(matrix: list[list[int]]) -> int:
    # Wrong on purpose: counts every copy of a value, so one row can add more than one.
    counts: dict[int, int] = {}
    for row in matrix:
        for value in row:
            counts[value] = counts.get(value, 0) + 1
            if counts[value] == len(matrix):
                return value
    return -1
