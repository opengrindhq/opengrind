class ReplaceRange:
    """Replaces the text from start with other text, and remembers what it removed so it can put it back."""

    def __init__(self, start, removed, inserted):
        self.start = start
        self.removed = removed
        self.inserted = inserted

    def apply(self, doc):
        doc.replace(self.start, self.start + len(self.removed), self.inserted)

    def undo(self, doc):
        doc.replace(self.start, self.start + len(self.inserted), self.removed)


class Batch:
    """Several commands that count as one: applied in order, undone in reverse."""

    def __init__(self, parts):
        self.parts = parts

    def apply(self, doc):
        for part in self.parts:
            part.apply(doc)

    def undo(self, doc):
        for part in reversed(self.parts):
            part.undo(doc)
