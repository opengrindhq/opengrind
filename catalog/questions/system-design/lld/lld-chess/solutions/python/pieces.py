"""How each kind of piece moves. A new kind of piece is one more line in KINDS."""


def step(sq, dr, df):
    """The square dr ranks and df files away, or -1 off the board."""
    r, f = sq // 8 + dr, sq % 8 + df
    return r * 8 + f if 0 <= r < 8 and 0 <= f < 8 else -1


class Movement:
    """How one kind of piece moves, leaving out check and the moves that depend on the game's past."""

    def attacks(self, board, sq, color):
        raise NotImplementedError

    def moves(self, board, sq, color):
        """Every square it attacks, except one its own side holds."""
        return [t for t in self.attacks(board, sq, color) if board.at(t) is None or board.at(t).color != color]


class Slider(Movement):
    """Rook, bishop and queen: any distance along a direction, stopping at the first piece."""

    def __init__(self, directions):
        self.directions = directions

    def attacks(self, board, sq, color):
        out = []
        for dr, df in self.directions:
            t = step(sq, dr, df)
            while t != -1:
                out.append(t)
                if board.at(t) is not None:
                    break
                t = step(t, dr, df)
        return out


class Leaper(Movement):
    """King and knight: a fixed set of jumps, whatever lies between."""

    def __init__(self, offsets):
        self.offsets = offsets

    def attacks(self, board, sq, color):
        return [t for t in (step(sq, dr, df) for dr, df in self.offsets) if t != -1]


class PawnMoves(Movement):
    """Forward onto an empty square, two from the starting rank, and diagonally forward only to capture."""

    def attacks(self, board, sq, color):
        dr = 1 if color == "w" else -1
        return [t for t in (step(sq, dr, -1), step(sq, dr, 1)) if t != -1]

    def moves(self, board, sq, color):
        dr = 1 if color == "w" else -1
        out = [t for t in self.attacks(board, sq, color) if board.at(t) is not None and board.at(t).color != color]
        one = step(sq, dr, 0)
        if one != -1 and board.at(one) is None:
            out.append(one)
            two = step(one, dr, 0)
            if sq // 8 == (1 if color == "w" else 6) and board.at(two) is None:
                out.append(two)
        return out


STRAIGHT = ((1, 0), (-1, 0), (0, 1), (0, -1))
DIAGONAL = ((1, 1), (1, -1), (-1, 1), (-1, -1))
JUMPS = ((1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2))

KINDS = {
    "K": Leaper(STRAIGHT + DIAGONAL),
    "Q": Slider(STRAIGHT + DIAGONAL),
    "R": Slider(STRAIGHT),
    "B": Slider(DIAGONAL),
    "N": Leaper(JUMPS),
    "P": PawnMoves(),
}


class Piece:
    """A colour, w or b, and a kind letter. How it moves comes from its kind; it never changes once made."""

    def __init__(self, color, kind):
        self.color = color
        self.kind = kind
        self.movement = KINDS[kind]

    def code(self):
        return self.color + self.kind
