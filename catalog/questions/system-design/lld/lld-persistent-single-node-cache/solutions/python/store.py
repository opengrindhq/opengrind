class LogStore:
    """A log on disk, kept here as a list. Changes go on the end, and a half-written tail is dropped when it is read back."""

    def __init__(self):
        self.changes = []
        self.torn_tail = False

    def append(self, change):
        self.changes.append(change)

    def append_torn(self):
        self.torn_tail = True

    def load(self):
        self.torn_tail = False
        return list(self.changes)

    def replace(self, changes):
        self.changes = list(changes)
        self.torn_tail = False

    def length(self):
        return len(self.changes)
