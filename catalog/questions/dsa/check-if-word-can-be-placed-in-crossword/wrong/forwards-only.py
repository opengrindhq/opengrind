def place_word_in_crossword(board: list[list[str]], word: str) -> bool:
    # Wrong on purpose: the word is only tried left to right and top to bottom, never read the other way.
    m, n = len(board), len(board[0])
    lines = list(board) + [[board[i][j] for i in range(m)] for j in range(n)]
    for line in lines:
        start = 0
        for end in range(len(line) + 1):
            if end == len(line) or line[end] == "#":
                stretch = line[start:end]
                if len(stretch) == len(word) and all(cell == " " or cell == letter for cell, letter in zip(stretch, word)):
                    return True
                start = end + 1
    return False
