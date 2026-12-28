def moves_to_chessboard(board: list[list[int]]) -> int:
    # Wrong on purpose: only the left column and the top row are read, so a broken cell elsewhere goes unseen.
    n = len(board)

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
