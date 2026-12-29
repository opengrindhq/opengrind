def common_element(matrix: list[list[int]]) -> int:
    rows = len(matrix)
    counts: dict[int, int] = {}
    for r, row in enumerate(matrix):
        seen: set[int] = set()
        for c, value in enumerate(row):
            repeat = value in seen  # this row is already in the value's tally
            if repeat:
                continue
            seen.add(value)
            tally = counts.get(value, 0) + 1
            counts[value] = tally
            if tally == rows:
                return value
    return -1
