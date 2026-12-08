from board import Board
from rules import RULES, StandardRule

PLAYING = "playing"
DRAW = "draw"
MAX_SIZE = 10


def other(mark):
    return "O" if mark == "X" else "X"


class Game:
    """One game at a time: whose turn it is, whether a move is allowed, and how the game stands."""

    def __init__(self):
        self.board = Board(3)
        self.line = 3
        self.mover = "X"
        self.result = PLAYING
        self.rule = StandardRule()

    def play(self, row, col):
        if self.result != PLAYING or not self.board.inside(row, col) or self.board.mark_at(row, col) != "":
            return False
        self.board.place(row, col, self.mover)
        opponent = other(self.mover)
        winner = self.rule.winner(self.board, row, col, self.line, opponent)
        if winner != "":
            self.result = winner
        elif self.board.is_full():
            self.result = DRAW
        self.mover = opponent
        return True

    def status(self):
        return self.result

    def turn(self):
        return self.mover if self.result == PLAYING else ""

    def cell(self, row, col):
        return self.board.mark_at(row, col) if self.board.inside(row, col) else ""

    def start(self, size, line):
        if not (3 <= size <= MAX_SIZE and 3 <= line <= size):
            return False
        self.board = Board(size)
        self.line = line
        self.mover = "X"
        self.result = PLAYING
        return True

    def set_rule(self, name):
        rule = RULES.get(name)
        if rule is None or not self.board.is_empty():
            return False
        self.rule = rule
        return True
