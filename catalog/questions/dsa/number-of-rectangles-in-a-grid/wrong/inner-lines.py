def count_rectangles(rows: int, cols: int) -> int:
    # Wrong on purpose: counts pairs among rows and cols edges, one short each way, so a border edge is left out.
    return (rows * (rows - 1) // 2) * (cols * (cols - 1) // 2)
