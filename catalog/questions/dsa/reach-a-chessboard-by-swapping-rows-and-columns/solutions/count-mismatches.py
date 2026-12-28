def moves_to_chessboard(board: list[list[int]]) -> int:
    n = len(board)
    # Every row must be the top row or its opposite. The row's first cell says which.
    for i in range(n):
        for j in range(n):
            if board[i][j] ^ board[i][0] ^ board[0][j] ^ board[0][0]:
                return -1

    def line_moves(values: list[int]) -> int:
        ones = 0
        mismatch0 = 0  # places that differ from 0, 1, 0, 1, ...
        for place in range(n):
            ones += values[place]
            if values[place] != place % 2:
                mismatch0 += 1
        mismatch1 = n - mismatch0  # places that differ from 1, 0, 1, 0, ...
        if n % 2 == 0:
            if ones != n // 2:
                return -1
            swaps = min(mismatch0, mismatch1) // 2
        elif ones == n // 2:
            swaps = mismatch0 // 2
        elif ones == (n + 1) // 2:
            swaps = mismatch1 // 2
        else:
            return -1
        return swaps

    rows = line_moves([row[0] for row in board])
    cols = line_moves(board[0])
    if rows < 0 or cols < 0:
        return -1
    return rows + cols
