def find_words(board, words):
    rows, cols = len(board), len(board[0])
    seen = [[False] * cols for _ in range(rows)]

    def walk(r, c, word, i):
        if board[r][c] != word[i]:
            return False
        if i == len(word) - 1:
            return True
        seen[r][c] = True
        found = False
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols and not seen[nr][nc] and walk(nr, nc, word, i + 1):
                found = True
                break
        seen[r][c] = False
        return found

    out = []
    for word in words:
        if any(walk(r, c, word, 0) for r in range(rows) for c in range(cols)):
            out.append(word)
    return out
