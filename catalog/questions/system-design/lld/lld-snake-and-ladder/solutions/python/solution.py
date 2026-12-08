from board import Board
from game import Game


class SnakeAndLadder:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self, size, players):
        self.board = Board(size)
        self.game = Game(self.board, players)

    def add_snake(self, head, tail):
        return self.board.add_snake(head, tail)

    def add_ladder(self, foot, top):
        return self.board.add_ladder(foot, top)

    def take_turn(self, roll):
        return self._square_of(self.game.play([roll]))

    def position(self, player):
        return self._square_of(self.game.player(player))

    def current_player(self):
        return self._number_of(self.game.current())

    def winner(self):
        return self._number_of(self.game.winner())

    def use_dice(self, count, faces):
        return self.game.use_dice(count, faces)

    def roll_dice(self, values):
        return self._square_of(self.game.play(values))

    def set_extra_turn(self, total):
        return self.game.set_extra_turn(total)

    @staticmethod
    def _square_of(player):
        return -1 if player is None else player.square

    @staticmethod
    def _number_of(player):
        return 0 if player is None else player.number
