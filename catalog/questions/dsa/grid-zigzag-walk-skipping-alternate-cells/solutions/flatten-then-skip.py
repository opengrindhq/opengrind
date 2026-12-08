def zigzag_traversal(grid: list[list[int]]) -> list[int]:
    walk = []
    for row_number, row in enumerate(grid):
        walk.extend(row if row_number % 2 == 0 else row[::-1])
    return walk[::2]
