def moves_to_chessboard(board: list[list[int]]) -> int:
    # Wrong on purpose: only the chessboard with 0 in the top-left corner is accepted as a target.
    n = len(board)
    for i in range(n):
        for j in range(n):
            if board[i][j] ^ board[i][0] ^ board[0][j] ^ board[0][0]:
                return -1

    def line_moves(values: list[int]) -> int:
        target0 = [i % 2 for i in range(n)]
        if sum(values) != sum(target0):
            return -1
        return sum(1 for v, t in zip(values, target0) if v != t) // 2

    rows = line_moves([board[i][0] for i in range(n)])
    cols = line_moves(board[0])
    if rows < 0 or cols < 0:
        return -1
    return rows + cols
