def cells_in_range(s: str) -> list[str]:
    first_col, first_row = ord(s[0]), int(s[1])
    last_col, last_row = ord(s[3]), int(s[4])
    cells = []
    for row in range(first_row, last_row + 1):
        for col in range(first_col, last_col + 1):
            letter = chr(col)
            cell = letter + str(row)
            cells.append(cell)
    # Sorting as text works because every cell is one letter and one digit.
    ordered = sorted(cells)
    return ordered
