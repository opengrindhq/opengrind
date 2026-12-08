from board import Board
from models import Cell

PLAYERS = ("A", "B")


class Game:
    """Owns a board for each player, and decides whose turn it is and which shots are allowed."""

    def __init__(self, size):
        self.boards = {player: Board(size) for player in PLAYERS}
        self.started = False
        self.on_turn = None
        self.victor = None

    @staticmethod
    def other(player):
        return PLAYERS[1] if player == PLAYERS[0] else PLAYERS[0]

    def place(self, player, ship):
        board = self.boards.get(player)
        return board is not None and not self.started and board.place(ship)

    def ship_count(self, player):
        board = self.boards.get(player)
        return 0 if board is None else board.ship_count()

    def start(self):
        if self.started or any(board.ship_count() == 0 for board in self.boards.values()):
            return False
        self.started = True
        self.on_turn = PLAYERS[0]
        return True

    def fire(self, player, row, col):
        """miss, hit, sunk or win; None when the shot is not allowed."""
        if not self.started or self.victor is not None or player != self.on_turn:
            return None
        target = self.boards[self.other(player)]
        result = target.receive(Cell(row, col))
        if result is None:
            return None
        if target.remaining() == 0:
            self.victor = player
            self.on_turn = None
            return "win"
        self.on_turn = self.other(player)
        return result

    def turn(self):
        return self.on_turn

    def winner(self):
        return self.victor

    def remaining(self, player):
        board = self.boards.get(player)
        return 0 if board is None else board.remaining()

    def view(self, viewer, owner):
        if viewer not in self.boards or owner not in self.boards:
            return None
        return self.boards[owner].render(viewer == owner)
