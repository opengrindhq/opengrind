from dataclasses import dataclass


@dataclass(frozen=True)
class Cell:
    x: int
    y: int
    ch: str


class Box:
    """A hollow rectangle: + at the corners, - along the top and bottom, | down the sides."""

    def __init__(self, x, y, w, h):
        self.x = x
        self.y = y
        self.w = w
        self.h = h

    @staticmethod
    def of(x, y, w, h):
        return Box(x, y, w, h) if w >= 2 and h >= 2 else None

    def _on_border(self, col, row):
        return col in (self.x, self.x + self.w - 1) or row in (self.y, self.y + self.h - 1)

    def cells(self):
        out = []
        for row in range(self.y, self.y + self.h):
            for col in range(self.x, self.x + self.w):
                if not self._on_border(col, row):
                    continue
                side = col in (self.x, self.x + self.w - 1)
                end = row in (self.y, self.y + self.h - 1)
                out.append(Cell(col, row, "+" if side and end else "-" if end else "|"))
        return out

    def covers(self, x, y):
        inside = self.x <= x < self.x + self.w and self.y <= y < self.y + self.h
        return inside and self._on_border(x, y)

    def moved(self, dx, dy):
        return Box(self.x + dx, self.y + dy, self.w, self.h)


class Line:
    """A horizontal line of - or a vertical line of |, both ends included."""

    def __init__(self, x1, y1, x2, y2):
        self.x1 = x1
        self.y1 = y1
        self.x2 = x2
        self.y2 = y2

    @staticmethod
    def of(x1, y1, x2, y2):
        return Line(x1, y1, x2, y2) if y1 == y2 or x1 == x2 else None

    def _horizontal(self):
        return self.y1 == self.y2

    def cells(self):
        if self._horizontal():
            return [Cell(x, self.y1, "-") for x in range(min(self.x1, self.x2), max(self.x1, self.x2) + 1)]
        return [Cell(self.x1, y, "|") for y in range(min(self.y1, self.y2), max(self.y1, self.y2) + 1)]

    def covers(self, x, y):
        if self._horizontal():
            return y == self.y1 and min(self.x1, self.x2) <= x <= max(self.x1, self.x2)
        return x == self.x1 and min(self.y1, self.y2) <= y <= max(self.y1, self.y2)

    def moved(self, dx, dy):
        return Line(self.x1 + dx, self.y1 + dy, self.x2 + dx, self.y2 + dy)


class Text:
    """Characters written left to right along one row, spaces included."""

    def __init__(self, x, y, text):
        self.x = x
        self.y = y
        self.text = text

    @staticmethod
    def of(x, y, text):
        return Text(x, y, text) if text and "\n" not in text else None

    def cells(self):
        return [Cell(self.x + i, self.y, ch) for i, ch in enumerate(self.text)]

    def covers(self, x, y):
        return self.y == y and self.x <= x < self.x + len(self.text)

    def moved(self, dx, dy):
        return Text(self.x + dx, self.y + dy, self.text)
