class TicTacToe:
    def __init__(self, n):
        self.n = n
        self.board = [[0] * n for _ in range(n)]

    def move(self, row, col, player):
        n, b = self.n, self.board
        b[row][col] = player
        lines = [b[r] for r in range(n)]
        lines += [[b[r][c] for r in range(n)] for c in range(n)]
        lines.append([b[i][i] for i in range(n)])
        lines.append([b[i][n - 1 - i] for i in range(n)])
        for line in lines:
            if line[0] and all(x == line[0] for x in line):
                return line[0]
        return 0
