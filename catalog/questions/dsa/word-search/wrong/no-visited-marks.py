def exist(board: list[list[str]], word: str) -> bool:
    # Wrong on purpose: no cell is ever marked, so one cell can be used twice in the same word.
    rows, cols = len(board), len(board[0])

    def search(r, c, i):
        if not (0 <= r < rows and 0 <= c < cols) or board[r][c] != word[i]:
            return False
        if i == len(word) - 1:
            return True
        return any(search(r + dr, c + dc, i + 1) for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)))

    return any(search(r, c, 0) for r in range(rows) for c in range(cols))
