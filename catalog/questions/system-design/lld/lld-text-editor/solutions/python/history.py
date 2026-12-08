from models import Entry


class History:
    """Runs commands and keeps the steps that can be undone or redone, with the state around each one."""

    def __init__(self):
        self.undo_stack = []
        self.redo_stack = []

    def run(self, command, doc, after):
        before = doc.snapshot()
        command.apply(doc)
        doc.restore(after)
        self.undo_stack.append(Entry(command, before, after))
        self.redo_stack.clear()

    def undo(self, doc):
        if not self.undo_stack:
            return False
        entry = self.undo_stack.pop()
        entry.command.undo(doc)
        doc.restore(entry.before)
        self.redo_stack.append(entry)
        return True

    def redo(self, doc):
        if not self.redo_stack:
            return False
        entry = self.redo_stack.pop()
        entry.command.apply(doc)
        doc.restore(entry.after)
        self.undo_stack.append(entry)
        return True
