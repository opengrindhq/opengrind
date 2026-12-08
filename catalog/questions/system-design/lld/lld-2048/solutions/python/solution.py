from game import Game


class Game2048:
    """The class the tests call. It only passes calls along to the game."""

    def __init__(self, size, target):
        self.game = Game(size, target)

    def set_tile(self, row, col, value):
        return self.game.set_tile(row, col, value)

    def tile(self, row, col):
        return self.game.tile(row, col)

    def row_values(self, row):
        return self.game.row_values(row)

    def slide(self, direction):
        return self.game.slide(direction)

    def move(self, direction, pick, value):
        return self.game.move(direction, pick, value)

    def score(self):
        return self.game.score()

    def status(self):
        return self.game.status()

    def best_tile(self):
        return self.game.best_tile()
