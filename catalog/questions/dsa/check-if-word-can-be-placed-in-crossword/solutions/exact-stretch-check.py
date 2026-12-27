def place_word_in_crossword(board: list[list[str]], word: str) -> bool:
    return fits_across(board, word) or fits_down(board, word)


def fits_across(board: list[list[str]], word: str) -> bool:
    for row in range(len(board)):
        if fits_in_line(board[row], word):
            return True
    return False


def fits_down(board: list[list[str]], word: str) -> bool:
    for col in range(len(board[0])):
        column = [cells[col] for cells in board]
        if fits_in_line(column, word):
            return True
    return False


def fits_in_line(line: list[str], word: str) -> bool:
    # A stretch ends at a blocked cell, or just past the last cell. The word must fill one exactly.
    start = 0
    for end in range(len(line) + 1):
        if end == len(line) or line[end] == "#":
            stretch = line[start:end]
            length = len(stretch)
            if length == len(word):
                forwards = fills(stretch, word)
                backwards = fills(stretch, word[::-1])
                if forwards or backwards:
                    return True
            start = end + 1
    return False


def fills(stretch: list[str], letters: str) -> bool:
    for k in range(len(stretch)):
        letter = letters[k]
        cell = stretch[k]
        if cell != " " and cell != letter:
            return False
    return True
