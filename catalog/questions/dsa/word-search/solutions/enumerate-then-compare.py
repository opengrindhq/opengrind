def exist(board: list[list[str]], word: str) -> bool:
    rows, cols = len(board), len(board[0])

    def extend(path):
        # Build every path of the word's length that starts with these cells, and compare each whole one.
        if len(path) == len(word):
            letters = "".join(board[r][c] for r, c in path)
            return letters == word
        r, c = path[-1]
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < rows and 0 <= nc < cols and (nr, nc) not in path:
                if extend(path + [(nr, nc)]):
                    return True
        return False

    for r in range(rows):
        for c in range(cols):
            if extend([(r, c)]):
                return True
    return False
