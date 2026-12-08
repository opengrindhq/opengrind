def count_rectangles(rows: int, cols: int) -> int:
    # Wrong on purpose: adds one placement count per height into a running total kept as a signed 32-bit integer.
    vertical = (cols + 1) * cols // 2
    total = 0
    for h in range(1, rows + 1):
        total += (rows - h + 1) * vertical
        total = ((total + (1 << 31)) % (1 << 32)) - (1 << 31)
    return total
