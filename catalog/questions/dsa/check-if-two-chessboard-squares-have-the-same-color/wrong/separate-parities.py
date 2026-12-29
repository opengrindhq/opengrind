def check_two_chessboards(coordinate1: str, coordinate2: str) -> bool:
    # Wrong on purpose: needs the column parities and the row parities to match, so a diagonal pair fails.
    def same_parity(first: int, second: int) -> bool:
        match = first % 2 == second % 2
        return match

    same_column = same_parity(ord(coordinate1[0]) - ord("a") + 1, ord(coordinate2[0]) - ord("a") + 1)
    same_row = same_parity(int(coordinate1[1]), int(coordinate2[1]))
    return same_column and same_row
