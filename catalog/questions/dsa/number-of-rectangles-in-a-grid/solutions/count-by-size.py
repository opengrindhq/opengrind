def count_rectangles(rows: int, cols: int) -> int:
    total = 0
    for h in range(1, rows + 1):
        for w in range(1, cols + 1):
            total += (rows - h + 1) * (cols - w + 1)
    return total
