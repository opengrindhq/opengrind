from board import Board
from game import Game


class Minesweeper:
    """The class the tests call. It only passes calls along to the game."""

    def __init__(self, rows, cols, mines):
        self.game = Game(Board(rows, cols, mines))

    def reveal(self, row, col):
        return self.game.reveal(row, col)

    def cell_at(self, row, col):
        return self.game.cell_at(row, col)

    def state(self):
        return self.game.state()

    def safe_left(self):
        return self.game.safe_left()

    def mine_count(self):
        return self.game.mine_count()

    def flag(self, row, col):
        return self.game.flag(row, col)

    def unflag(self, row, col):
        return self.game.unflag(row, col)

    def flags_left(self):
        return self.game.flags_left()

    def chord(self, row, col):
        return self.game.chord(row, col)

    def safe_start(self, on):
        self.game.set_safe_start(on)
