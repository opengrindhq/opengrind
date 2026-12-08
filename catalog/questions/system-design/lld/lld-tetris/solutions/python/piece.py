class Piece:
    """The falling piece: a shape, which of its turns it shows, and where its box's top left corner is.
    Moving or turning makes a new piece, so a move can be tried before it is kept."""

    def __init__(self, shape, turn, row, col):
        self.shape = shape
        self.turn = turn
        self.row = row
        self.col = col

    def cells(self):
        return [(self.row + r, self.col + c) for r, c in self.shape.cells(self.turn)]

    def moved(self, dr, dc):
        return Piece(self.shape, self.turn, self.row + dr, self.col + dc)

    def turned(self):
        return Piece(self.shape, (self.turn + 1) % 4, self.row, self.col)
