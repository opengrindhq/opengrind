from models import Snapshot


class Document:
    """The text, the cursor and the selection. It changes only when told to."""

    def __init__(self):
        self.chars = ""
        self.cursor = 0
        self.selection = None

    def text(self):
        return self.chars

    def length(self):
        return len(self.chars)

    def slice(self, start, end):
        return self.chars[start:end]

    def replace(self, start, end, replacement):
        self.chars = self.chars[:start] + replacement + self.chars[end:]

    def line(self, n):
        lines = self.chars.split("\n")
        return "" if n < 0 or n >= len(lines) else lines[n]

    def line_count(self):
        return len(self.chars.split("\n"))

    def snapshot(self):
        return Snapshot(self.cursor, self.selection)

    def restore(self, snapshot):
        self.cursor = snapshot.cursor
        self.selection = snapshot.selection
