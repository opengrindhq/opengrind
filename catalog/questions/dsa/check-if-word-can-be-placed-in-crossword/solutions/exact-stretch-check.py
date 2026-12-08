def place_word_in_crossword(board: list[list[str]], word: str) -> bool:
    m, n = len(board), len(board[0])
    for row in board:
        if fits_in_line(row, word):
            return True
    for j in range(n):
        column = [board[i][j] for i in range(m)]
        if fits_in_line(column, word):
            return True
    return False


def fits_in_line(line: list[str], word: str) -> bool:
    # Split the line at blocked cells; the word must fill one whole stretch, read either way.
    start = 0
    for end in range(len(line) + 1):
        if end == len(line) or line[end] == "#":
            stretch = line[start:end]
            if len(stretch) == len(word) and (fills(stretch, word) or fills(stretch, word[::-1])):
                return True
            start = end + 1
    return False


def fills(stretch: list[str], word: str) -> bool:
    return all(cell == " " or cell == letter for cell, letter in zip(stretch, word))
