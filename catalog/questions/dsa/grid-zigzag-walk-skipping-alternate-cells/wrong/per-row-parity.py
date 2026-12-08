def zigzag_traversal(grid: list[list[int]]) -> list[int]:
    # Wrong on purpose: the skip restarts at every row, so an odd-length row shifts the next row's pattern.
    result = []
    for row_number, row in enumerate(grid):
        cells = row if row_number % 2 == 0 else row[::-1]
        result.extend(cells[::2])
    return result
