from board import other
from pieces import Piece

# The squares a king or rook must still stand on, never having moved, for castling: a1, e1, h1, a8, e8, h8.
HOMES = {0: "wR", 4: "wK", 7: "wR", 56: "bR", 60: "bK", 63: "bR"}


class Move:
    """From one square to another. kind is empty for an ordinary move, or castle or en-passant."""

    def __init__(self, origin, target, kind=""):
        self.origin = origin
        self.target = target
        self.kind = kind


class Position:
    """All the next move depends on: the board, the side to move, the kings and rooks that have never moved,
    and the square a pawn has just passed over. A move never changes a position; it makes the next one."""

    def __init__(self, board, mover, unmoved, passed):
        self.board = board
        self.mover = mover
        self.unmoved = unmoved
        self.passed = passed

    @staticmethod
    def start(board, mover):
        unmoved = frozenset(sq for sq, code in HOMES.items() if board.at(sq) is not None and board.at(sq).code() == code)
        return Position(board, mover, unmoved, -1)

    def in_check(self):
        return self.board.attacked(self.board.king_of(self.mover), other(self.mover))

    def legal_moves(self):
        candidates = []
        for sq in range(64):
            p = self.board.at(sq)
            if p is not None and p.color == self.mover:
                candidates.extend(Move(sq, t) for t in p.movement.moves(self.board, sq, self.mover))
        candidates.extend(self.castles())
        candidates.extend(self.en_passant())
        return [m for m in candidates if not self.exposes_king(m)]

    def exposes_king(self, move):
        """Whether this move would leave the mover's own king attacked."""
        nxt = self.after(move)
        return nxt.board.attacked(nxt.board.king_of(self.mover), nxt.mover)

    def castles(self):
        row = 0 if self.mover == "w" else 56
        enemy = other(self.mover)
        if row + 4 not in self.unmoved or self.in_check():
            return []
        out = []
        # The rook's file, the files that must be empty, the files the king crosses, and where the king lands.
        for rook, empty, crossed, lands in ((7, (5, 6), (5, 6), 6), (0, (1, 2, 3), (3, 2), 2)):
            if row + rook in self.unmoved and all(self.board.at(row + f) is None for f in empty) \
                    and not any(self.board.attacked(row + f, enemy) for f in crossed):
                out.append(Move(row + 4, row + lands, "castle"))
        return out

    def en_passant(self):
        if self.passed == -1:
            return []
        out = []
        for sq in range(64):
            p = self.board.at(sq)
            if p is not None and p.color == self.mover and p.kind == "P" \
                    and self.passed in p.movement.attacks(self.board, sq, self.mover):
                out.append(Move(sq, self.passed, "en-passant"))
        return out

    def after(self, move):
        """The position once this move is played. A pawn that reaches the last rank becomes a queen."""
        board = self.board.copy()
        piece = board.at(move.origin)
        board.put(move.origin, None)
        if move.kind == "en-passant":
            board.put(move.target - 8 if self.mover == "w" else move.target + 8, None)
        if move.kind == "castle":
            row = move.origin - move.origin % 8
            rook_from, rook_to = (row + 7, row + 5) if move.target % 8 == 6 else (row, row + 3)
            board.put(rook_to, board.at(rook_from))
            board.put(rook_from, None)
        if piece.kind == "P" and move.target // 8 == (7 if self.mover == "w" else 0):
            piece = Piece(self.mover, "Q")
        board.put(move.target, piece)
        double_step = piece.kind == "P" and abs(move.target - move.origin) == 16
        passed = (move.origin + move.target) // 2 if double_step else -1
        return Position(board, other(self.mover), self.unmoved - {move.origin, move.target}, passed)

    def status(self):
        """playing, check, white wins, black wins or stalemate, for the side to move."""
        check = self.in_check()
        if self.legal_moves():
            return "check" if check else "playing"
        if not check:
            return "stalemate"
        return "white wins" if self.mover == "b" else "black wins"
