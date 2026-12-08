class TicTacToe:
    # Wrong on purpose: only the row and column of the move are checked, never the diagonals.
    def __init__(self, n):
        self.n = n
        self.board = [[0] * n for _ in range(n)]

    def move(self, row, col, player):
        n, b = self.n, self.board
        b[row][col] = player
        if all(b[row][c] == player for c in range(n)) or all(b[r][col] == player for r in range(n)):
            return player
        return 0
