def find_words(board, words):
    rows, cols = len(board), len(board[0])
    seen = [[False] * cols for _ in range(rows)]

    def walk(r, c, word, i):
        if board[r][c] != word[i]:
            return False
        matched = i + 1  # letters of the word spelled so far
        if matched == len(word):
            return True
        seen[r][c] = True
        spelled = False
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols and not seen[nr][nc] and walk(nr, nc, word, matched):
                spelled = True
                break
        seen[r][c] = False
        return spelled

    found = []
    for word in words:
        if any(walk(r, c, word, 0) for r in range(rows) for c in range(cols)):
            found.append(word)
    return found
