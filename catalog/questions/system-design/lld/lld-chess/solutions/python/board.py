from pieces import Piece

FILES = "abcdefgh"
BACK_RANK = "RNBQKBNR"


def parse(name):
    """The index of a square such as e4, from 0 for a1 to 63 for h8, or -1 if the name is not a square."""
    if len(name) != 2 or name[0] not in FILES or name[1] not in "12345678":
        return -1
    return (int(name[1]) - 1) * 8 + FILES.index(name[0])


def square_name(sq):
    return FILES[sq % 8] + str(sq // 8 + 1)


def other(color):
    return "b" if color == "w" else "w"


class Board:
    """64 squares, each empty or holding a piece. It answers questions about squares, never about whose turn it is."""

    def __init__(self, cells=None):
        self.cells = list(cells) if cells is not None else [None] * 64

    @staticmethod
    def standard():
        board = Board()
        for f in range(8):
            board.put(f, Piece("w", BACK_RANK[f]))
            board.put(8 + f, Piece("w", "P"))
            board.put(48 + f, Piece("b", "P"))
            board.put(56 + f, Piece("b", BACK_RANK[f]))
        return board

    @staticmethod
    def read(entries):
        """A board from entries such as wKe1, or None when an entry is malformed, a square is used twice,
        a side has other than one king, or a pawn stands on the first or last rank."""
        board = Board()
        for entry in entries:
            if len(entry) != 4 or entry[0] not in "wb" or entry[1] not in "KQRBNP":
                return None
            sq = parse(entry[2:])
            if sq == -1 or board.at(sq) is not None:
                return None
            if entry[1] == "P" and sq // 8 in (0, 7):
                return None
            board.put(sq, Piece(entry[0], entry[1]))
        kings = [p.color for p in board.cells if p is not None and p.kind == "K"]
        return board if sorted(kings) == ["b", "w"] else None

    def at(self, sq):
        return self.cells[sq]

    def put(self, sq, piece):
        self.cells[sq] = piece

    def copy(self):
        return Board(self.cells)

    def king_of(self, color):
        for sq in range(64):
            p = self.cells[sq]
            if p is not None and p.color == color and p.kind == "K":
                return sq
        return -1

    def attacked(self, sq, by):
        """Whether any piece of colour by attacks this square."""
        for s in range(64):
            p = self.cells[s]
            if p is not None and p.color == by and sq in p.movement.attacks(self, s, by):
                return True
        return False
