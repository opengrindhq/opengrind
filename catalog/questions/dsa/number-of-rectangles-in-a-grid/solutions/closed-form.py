def count_rectangles(rows: int, cols: int) -> int:
    horizontal = (rows + 1) * rows // 2
    vertical = (cols + 1) * cols // 2
    return horizontal * vertical
