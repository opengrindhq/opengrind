from layout import PatternLayout
from models import Level


class Destination:
    """One place lines go: its own format, lowest level and buffer, in front of a sink."""

    def __init__(self, name, sink):
        self.name = name
        self.sink = sink
        self.layout = PatternLayout(PatternLayout.DEFAULT)
        self.threshold = 0
        self.buffer_size = 0
        self.held = []

    def set_format(self, pattern):
        self.layout = PatternLayout(pattern)

    def set_threshold(self, rank):
        self.threshold = rank

    def accept(self, event):
        if Level.rank(event.level) < self.threshold:
            return False
        self.held.append(self.layout.format(event))
        if self.buffer_size == 0 or len(self.held) >= self.buffer_size or event.level == "error":
            self.flush()
        return True

    def flush(self):
        moved = len(self.held)
        for line in self.held:
            self.sink.write(line)
        self.held.clear()
        return moved

    def set_buffer(self, size):
        self.flush()
        self.buffer_size = size
