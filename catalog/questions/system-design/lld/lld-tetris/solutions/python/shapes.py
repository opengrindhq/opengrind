class Shape:
    """One of the seven pieces: its letter, the size of the square box it turns in, and its cells in each of the
    four turns, as (row, column) inside the box. A turn is a quarter turn clockwise."""

    def __init__(self, letter, size, cells):
        self.letter = letter
        self.size = size
        self.turns = [sorted(cells)]
        for _ in range(3):
            self.turns.append(sorted((c, size - 1 - r) for r, c in self.turns[-1]))

    def cells(self, turn):
        return self.turns[turn]


SHAPES = {
    "I": Shape("I", 4, [(1, 0), (1, 1), (1, 2), (1, 3)]),
    "O": Shape("O", 2, [(0, 0), (0, 1), (1, 0), (1, 1)]),
    "T": Shape("T", 3, [(0, 1), (1, 0), (1, 1), (1, 2)]),
    "S": Shape("S", 3, [(0, 1), (0, 2), (1, 0), (1, 1)]),
    "Z": Shape("Z", 3, [(0, 0), (0, 1), (1, 1), (1, 2)]),
    "J": Shape("J", 3, [(0, 0), (1, 0), (1, 1), (1, 2)]),
    "L": Shape("L", 3, [(0, 2), (1, 0), (1, 1), (1, 2)]),
}
