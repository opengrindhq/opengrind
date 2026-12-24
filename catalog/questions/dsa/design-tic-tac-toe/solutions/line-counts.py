class TicTacToe:
    def __init__(self, n):
        self.n = n
        # One tally per player on each line. Place 0 is unused, so a player's number is their place.
        self.rows = [None, [0] * n, [0] * n]
        self.cols = [None, [0] * n, [0] * n]
        self.diag = [0, 0, 0]
        self.anti = [0, 0, 0]

    def move(self, row, col, player):
        n = self.n
        self.rows[player][row] += 1
        self.cols[player][col] += 1
        if row == col:
            self.diag[player] += 1
        if row + col == n - 1:
            self.anti[player] += 1
        if (self.rows[player][row] == n or self.cols[player][col] == n
                or self.diag[player] == n or self.anti[player] == n):
            return player
        return 0
