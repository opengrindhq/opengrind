def exist(board: list[list[str]], word: str) -> bool:
    # Wrong on purpose: a cell stays marked after its branch fails, so later paths can't use it.
    rows, cols = len(board), len(board[0])
    seen = set()

    def search(r, c, i):
        if not (0 <= r < rows and 0 <= c < cols) or (r, c) in seen or board[r][c] != word[i]:
            return False
        if i == len(word) - 1:
            return True
        seen.add((r, c))
        return any(search(r + dr, c + dc, i + 1) for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)))

    for row in range(rows):
        for col in range(cols):
            if search(row, col, 0):
                return True
    return False
