def place_word_in_crossword(board: list[list[str]], word: str) -> bool:
    # Wrong on purpose: the word may sit anywhere inside a longer stretch, so the cells beside it are never checked.
    m, n = len(board), len(board[0])
    lines = list(board) + [[board[i][j] for i in range(m)] for j in range(n)]
    k = len(word)
    for line in lines:
        start = 0
        for end in range(len(line) + 1):
            if end == len(line) or line[end] == "#":
                stretch = line[start:end]
                for a in range(len(stretch) - k + 1):
                    window = stretch[a:a + k]
                    for w in (word, word[::-1]):
                        if all(c == " " or c == l for c, l in zip(window, w)):
                            return True
                start = end + 1
    return False
