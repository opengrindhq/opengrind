def count_rectangles(rows: int, cols: int) -> int:
    # Wrong on purpose: counts only square blocks.
    total = 0
    for k in range(1, min(rows, cols) + 1):
        total += (rows - k + 1) * (cols - k + 1)
    return total
