from board import Board, other, parse, square_name
from position import Position

LIVE = ("playing", "check")
NAMES = {"w": "white", "b": "black"}


class Game:
    """One game: the position now, the positions before it, and how the game stands."""

    def __init__(self):
        self.position = Position.start(Board.standard(), "w")
        self.history = []
        self.result = "playing"

    def live(self):
        return self.result in LIVE

    def move(self, origin, target):
        if not self.live():
            return False
        a, b = parse(origin), parse(target)
        for m in self.position.legal_moves():
            if m.origin == a and m.target == b:
                self.history.append(self.position)
                self.position = self.position.after(m)
                self.result = self.position.status()
                return True
        return False

    def moves_from(self, square):
        sq = parse(square)
        if not self.live() or sq == -1:
            return []
        return sorted(square_name(m.target) for m in self.position.legal_moves() if m.origin == sq)

    def piece_at(self, square):
        sq = parse(square)
        if sq == -1 or self.position.board.at(sq) is None:
            return ""
        return self.position.board.at(sq).code()

    def turn(self):
        return NAMES[self.position.mover] if self.live() else ""

    def status(self):
        return self.result

    def setup(self, pieces, to_move):
        mover = {"white": "w", "black": "b"}.get(to_move)
        board = Board.read(pieces)
        if mover is None or board is None:
            return False
        if board.attacked(board.king_of(other(mover)), mover):
            return False
        self.position = Position.start(board, mover)
        self.history = []
        self.result = self.position.status()
        return True

    def agree_draw(self):
        if not self.live():
            return False
        self.result = "draw"
        return True

    def undo(self):
        if not self.history or self.result == "draw":
            return False
        self.position = self.history.pop()
        self.result = self.position.status()
        return True
