def check_two_chessboards(coordinate1: str, coordinate2: str) -> bool:
    def shade(square: str) -> int:
        column = ord(square[0]) - ord("a") + 1
        row = int(square[1])
        return (column + row) % 2

    return shade(coordinate1) == shade(coordinate2)
