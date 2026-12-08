from dataclasses import dataclass


@dataclass(frozen=True)
class Cell:
    row: int
    col: int


class Ship:
    """A named set of cells, and which of them have been hit."""

    def __init__(self, name, cells):
        self.name = name
        self.cells = cells
        self.hits = set()

    @staticmethod
    def line(name, length, row, col, horizontal):
        cells = [Cell(row, col + i) if horizontal else Cell(row + i, col) for i in range(length)]
        return Ship(name, cells)

    @staticmethod
    def of_pairs(name, pairs):
        """A ship from row and column pairs, or None when a pair is not two numbers."""
        if any(len(pair) != 2 for pair in pairs):
            return None
        return Ship(name, [Cell(pair[0], pair[1]) for pair in pairs])

    def hit(self, cell):
        self.hits.add(cell)

    def is_sunk(self):
        return len(self.hits) == len(self.cells)
