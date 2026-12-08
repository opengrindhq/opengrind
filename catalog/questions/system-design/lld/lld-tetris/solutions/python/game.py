from bag import PieceBag
from board import Board
from piece import Piece
from recording import Recording
from shapes import SHAPES


class Game:
    """One game: the board, the falling piece, the bag, and every input it was given, in order."""

    def __init__(self, width, height, seed):
        self.board = Board(width, height)
        self.bag = PieceBag(seed)
        self.seed = seed
        self.state = "playing"
        self.cleared = 0
        self.log = []
        self.piece = None
        self.spawn()

    def spawn(self):
        shape = SHAPES[self.bag.take()]
        piece = Piece(shape, 0, 0, (self.board.width - shape.size) // 2)
        if self.board.fits(piece.cells()):
            self.piece = piece
        else:
            self.piece = None
            self.state = "over"

    def accept(self, letter):
        """Logs an input made while the game is being played, whatever its answer turns out to be."""
        if self.state != "playing":
            return False
        self.log.append(letter)
        return True

    def left(self):
        return self.accept("L") and self.place(self.piece.moved(0, -1))

    def right(self):
        return self.accept("R") and self.place(self.piece.moved(0, 1))

    def rotate(self):
        return self.accept("C") and self.place(self.piece.turned())

    def down(self):
        if not self.accept("D"):
            return False
        if self.place(self.piece.moved(1, 0)):
            return True
        self.lock()
        return False

    def drop(self):
        if not self.accept("H"):
            return -1
        while self.place(self.piece.moved(1, 0)):
            pass
        return self.lock()

    def press(self, letter):
        """Plays one logged input again: replay goes through the same calls as a player."""
        {"L": self.left, "R": self.right, "C": self.rotate, "D": self.down, "H": self.drop}[letter]()

    def place(self, candidate):
        if not self.board.fits(candidate.cells()):
            return False
        self.piece = candidate
        return True

    def lock(self):
        self.board.settle(self.piece.cells(), self.piece.shape.letter)
        rows = self.board.clear_full_rows()
        self.cleared += rows
        self.spawn()
        return rows

    def row(self, r):
        return self.board.row_text(r, self.piece.cells() if self.piece is not None else [])

    def lines(self):
        return self.cleared

    def status(self):
        return self.state

    def current(self):
        return self.piece.shape.letter if self.piece is not None else ""

    def next_piece(self):
        return self.bag.peek() if self.state != "over" else ""

    def pause(self):
        if self.state != "playing":
            return False
        self.state = "paused"
        return True

    def resume(self):
        if self.state != "paused":
            return False
        self.state = "playing"
        return True

    def recording(self):
        return Recording(self.board.width, self.board.height, self.seed, "".join(self.log))
