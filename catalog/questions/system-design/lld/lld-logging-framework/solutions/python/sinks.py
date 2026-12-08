class MemorySink:
    """Keeps written lines in memory, where a console or a file would print them."""

    def __init__(self):
        self.lines = []

    def write(self, line):
        self.lines.append(line)
