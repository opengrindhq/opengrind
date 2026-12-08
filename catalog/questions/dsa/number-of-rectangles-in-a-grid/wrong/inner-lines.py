def count_rectangles(rows: int, cols: int) -> int:
    # Wrong on purpose: chooses two of the rows and two of the columns, leaving out the outer edges.
    return (rows * (rows - 1) // 2) * (cols * (cols - 1) // 2)
