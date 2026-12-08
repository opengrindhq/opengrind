class TicTacToe:
    # Wrong on purpose: marks from both players are counted together on each line.
    def __init__(self, n):
        self.n = n
        self.rows = [0] * n
        self.cols = [0] * n
        self.diag = 0
        self.anti = 0

    def move(self, row, col, player):
        n = self.n
        self.rows[row] += 1
        self.cols[col] += 1
        if row == col:
            self.diag += 1
        if row + col == n - 1:
            self.anti += 1
        if self.rows[row] == n or self.cols[col] == n or self.diag == n or self.anti == n:
            return player
        return 0
