from models import Cell


class Board:
    """One player's grid: their ships, and the cells fired at."""

    def __init__(self, size):
        self.size = size
        self.ships = {}  # name to ship, in the order placed
        self.occupied = {}  # cell to the ship that covers it
        self.shots = set()

    def in_grid(self, cell):
        return 0 <= cell.row < self.size and 0 <= cell.col < self.size

    def place(self, ship):
        if not ship.name or ship.name in self.ships or not ship.cells:
            return False
        if len(set(ship.cells)) != len(ship.cells):
            return False
        for cell in ship.cells:
            if not self.in_grid(cell) or cell in self.occupied:
                return False
        self.ships[ship.name] = ship
        for cell in ship.cells:
            self.occupied[cell] = ship
        return True

    def ship_count(self):
        return len(self.ships)

    def receive(self, cell):
        """miss, hit or sunk; None when the cell is off the grid or was fired at before."""
        if not self.in_grid(cell) or cell in self.shots:
            return None
        self.shots.add(cell)
        ship = self.occupied.get(cell)
        if ship is None:
            return "miss"
        ship.hit(cell)
        return "sunk" if ship.is_sunk() else "hit"

    def remaining(self):
        return sum(1 for ship in self.ships.values() if not ship.is_sunk())

    def render(self, own):
        return ["".join(self._symbol(Cell(r, c), own) for c in range(self.size)) for r in range(self.size)]

    def _symbol(self, cell, own):
        ship = self.occupied.get(cell)
        fired = cell in self.shots
        if own:
            if ship is not None:
                return "x" if fired else "S"
            return "o" if fired else "."
        if not fired:
            return "."
        if ship is None:
            return "o"
        return "#" if ship.is_sunk() else "x"
