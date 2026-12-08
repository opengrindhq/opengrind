def check_two_chessboards(coordinate1: str, coordinate2: str) -> bool:
    # Wrong on purpose: needs the column parities and the row parities to match, so a diagonal pair fails.
    same_column = (ord(coordinate1[0]) - ord(coordinate2[0])) % 2 == 0
    same_row = (int(coordinate1[1]) - int(coordinate2[1])) % 2 == 0
    return same_column and same_row
