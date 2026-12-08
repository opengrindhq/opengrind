def find_words(board, words):
    rows, cols = len(board), len(board[0])

    def walk(r, c, word, i):
        if board[r][c] != word[i]:
            return False
        if i == len(word) - 1:
            return True
        # Forgets to mark the cell, so the walk can step straight back onto it.
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols and walk(nr, nc, word, i + 1):
                return True
        return False

    return [w for w in words if any(walk(r, c, w, 0) for r in range(rows) for c in range(cols))]
