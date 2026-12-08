from game import Game


class Chess:
    """The class the tests call. It only passes calls along to the game."""

    def __init__(self):
        self.game = Game()

    def move(self, origin, target):
        return self.game.move(origin, target)

    def moves_from(self, square):
        return self.game.moves_from(square)

    def piece_at(self, square):
        return self.game.piece_at(square)

    def turn(self):
        return self.game.turn()

    def status(self):
        return self.game.status()

    def setup(self, pieces, to_move):
        return self.game.setup(pieces, to_move)

    def agree_draw(self):
        return self.game.agree_draw()

    def undo(self):
        return self.game.undo()
