from game import Game


class TicTacToe:
    """The class the tests call. It only passes calls along to the game."""

    def __init__(self):
        self.game = Game()

    def play(self, row, col):
        return self.game.play(row, col)

    def status(self):
        return self.game.status()

    def turn(self):
        return self.game.turn()

    def cell(self, row, col):
        return self.game.cell(row, col)

    def start_game(self, size, line):
        return self.game.start(size, line)

    def set_rule(self, rule):
        return self.game.set_rule(rule)
