from dice import DiceCup
from turns import Player, TurnOrder


class Game:
    """Runs the turns: the die says how far, the board where the move ends, the turn order who goes next."""

    def __init__(self, board, count):
        self.board = board
        self.players = [Player(number) for number in range(1, count + 1)]
        self.turns = TurnOrder(count)
        self.die = DiceCup(1, 6)
        self.won_by = None

    def play(self, values):
        if self.won_by is not None:
            return None
        steps = self.die.steps(values)
        if steps < 0:
            return None
        player = self.players[self.turns.current()]
        target = player.square + steps
        if target <= self.board.size:
            player.square = self.board.land_on(target)
        if player.square == self.board.size:
            self.won_by = player
        else:
            self.turns.advance(steps)
        return player

    def player(self, number):
        return self.players[number - 1] if 1 <= number <= len(self.players) else None

    def current(self):
        return None if self.won_by is not None else self.players[self.turns.current()]

    def winner(self):
        return self.won_by

    def use_dice(self, count, faces):
        if not DiceCup.fits(count, faces):
            return False
        self.die = DiceCup(count, faces)
        return True

    def set_extra_turn(self, total):
        if total < 0:
            return False
        self.turns.set_extra_on(total)
        return True
