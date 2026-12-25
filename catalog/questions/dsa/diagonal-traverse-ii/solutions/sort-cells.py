def find_diagonal_order(nums: list[list[int]]) -> list[int]:
    cells = []
    for i, row in enumerate(nums):
        for j, value in enumerate(row):
            cells.append((i + j, -i, value))
    cells.sort()
    out = []
    for d, row_key, value in cells:
        out.append(value)
    return out
