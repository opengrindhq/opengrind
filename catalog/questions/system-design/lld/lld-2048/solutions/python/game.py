from board import Board
from directions import Direction
from rules import Doubling


class Game:
    """One game: the board, the merge rule, the target and the points so far."""

    def __init__(self, size, target):
        self.board = Board(size if 2 <= size <= 8 else 4)
        self.rule = Doubling()
        self.target = target if target >= 4 else 2048
        self.total = 0

    def set_tile(self, row, col, value):
        if not self.board.in_range(row, col) or (value != 0 and not self.rule.is_tile(value)):
            return False
        self.board.set(row, col, value)
        return True

    def tile(self, row, col):
        return self.board.get(row, col)

    def row_values(self, row):
        return self.board.row(row)

    def slide(self, direction):
        parsed = Direction.parse(direction)
        if parsed is None:
            return -1
        gain = self.board.slide(parsed, self.rule)
        if gain > 0:
            self.total += gain
        return gain

    def move(self, direction, pick, value):
        parsed = Direction.parse(direction)
        if parsed is None or pick < 0 or value not in (2, 4):
            return -1
        gain = self.board.slide(parsed, self.rule)
        if gain < 0:
            return -1
        self.total += gain
        self.board.place(pick, value)
        return gain

    def score(self):
        return self.total

    def status(self):
        if self.board.max_tile() >= self.target:
            return "won"
        return "playing" if self.board.has_move(self.rule) else "lost"

    def best_tile(self):
        return self.board.max_tile()
