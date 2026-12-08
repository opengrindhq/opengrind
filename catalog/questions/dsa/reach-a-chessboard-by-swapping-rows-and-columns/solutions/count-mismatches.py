def moves_to_chessboard(board: list[list[int]]) -> int:
    n = len(board)
    for i in range(n):
        for j in range(n):
            if board[i][j] ^ board[i][0] ^ board[0][j] ^ board[0][0]:
                return -1

    def line_moves(values: list[int]) -> int:
        target0 = [i % 2 for i in range(n)]
        ones = sum(values)
        mismatch0 = sum(1 for v, t in zip(values, target0) if v != t)
        if n % 2 == 0:
            if ones != n // 2:
                return -1
            return min(mismatch0, n - mismatch0) // 2
        if ones == n // 2:
            return mismatch0 // 2
        if ones == (n + 1) // 2:
            return (n - mismatch0) // 2
        return -1

    rows = line_moves([board[i][0] for i in range(n)])
    cols = line_moves(board[0])
    if rows < 0 or cols < 0:
        return -1
    return rows + cols
