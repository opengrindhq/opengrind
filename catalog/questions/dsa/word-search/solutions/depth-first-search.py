def exist(board: list[list[str]], word: str) -> bool:
    rows, cols = len(board), len(board[0])

    def search(r, c, i):
        if not (0 <= r < rows and 0 <= c < cols):
            return False
        wanted, letter = word[i], board[r][c]
        if letter != wanted:  # a cell in use holds "#", so it fails here too
            return False
        if i == len(word) - 1:
            return True
        board[r][c] = "#"  # in use on this path
        found = any(search(r + dr, c + dc, i + 1) for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)))
        board[r][c] = letter  # free the cell again when this branch fails
        return found

    return any(search(r, c, 0) for r in range(rows) for c in range(cols))
