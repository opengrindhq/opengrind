def cells_in_range(s: str) -> list[str]:
    first_col, first_row = ord(s[0]), int(s[1])
    last_col, last_row = ord(s[3]), int(s[4])
    cells = []
    for col in range(first_col, last_col + 1):
        letter = chr(col)
        for row in range(first_row, last_row + 1):
            cell = letter + str(row)
            cells.append(cell)
    return cells
