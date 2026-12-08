class Direction:
    """One of the four ways to slide. It maps a line number and a place along the line to a cell."""

    def __init__(self, name):
        self.name = name

    @staticmethod
    def parse(name):
        """The direction with this name, or None."""
        return DIRECTIONS.get(name)

    def at(self, size, line, pos):
        """The cell (row, col) at place pos of a line, where place 0 is the edge the tiles slide toward."""
        if self.name == "left":
            return (line, pos)
        if self.name == "right":
            return (line, size - 1 - pos)
        if self.name == "up":
            return (pos, line)
        return (size - 1 - pos, line)


DIRECTIONS = {name: Direction(name) for name in ("left", "right", "up", "down")}
