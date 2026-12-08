from game import Game
from models import Ship


class Battleship:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self, size):
        self.game = Game(size)

    def place_ship(self, player, name, length, row, col, horizontal):
        return self.game.place(player, Ship.line(name, length, row, col, horizontal))

    def place_shape(self, player, name, cells):
        ship = Ship.of_pairs(name, cells)
        return ship is not None and self.game.place(player, ship)

    def ship_count(self, player):
        return self.game.ship_count(player)

    def start(self):
        return self.game.start()

    def fire(self, player, row, col):
        result = self.game.fire(player, row, col)
        return "" if result is None else result

    def turn(self):
        player = self.game.turn()
        return "" if player is None else player

    def winner(self):
        player = self.game.winner()
        return "" if player is None else player

    def remaining(self, player):
        return self.game.remaining(player)

    def view(self, viewer, owner):
        rows = self.game.view(viewer, owner)
        return [] if rows is None else rows
