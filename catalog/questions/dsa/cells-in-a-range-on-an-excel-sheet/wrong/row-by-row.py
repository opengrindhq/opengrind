def cells_in_range(s: str) -> list[str]:
    # Wrong on purpose: lists the range row by row, the way a reader scans a page.
    first_col, first_row = s[0], int(s[1])
    last_col, last_row = s[3], int(s[4])
    cells = []
    for row in range(first_row, last_row + 1):
        for col in range(ord(first_col), ord(last_col) + 1):
            cells.append(chr(col) + str(row))
    return cells
