def check_two_chessboards(coordinate1: str, coordinate2: str) -> bool:
    column, row = ord(coordinate1[0]) - ord("a") + 1, int(coordinate1[1])
    end_column, end_row = ord(coordinate2[0]) - ord("a") + 1, int(coordinate2[1])
    same = True
    while column != end_column or row != end_row:
        if column != end_column:
            column += 1 if column < end_column else -1
        else:
            row += 1 if row < end_row else -1
        same = not same  # squares that share a side never share a color
    return same
