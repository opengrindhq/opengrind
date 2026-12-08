from commands import Batch, ReplaceRange
from document import Document
from history import History
from models import Selection, Snapshot


def ascii_upper(s):
    return "".join(chr(ord(c) - 32) if "a" <= c <= "z" else c for c in s)


class Editor:
    """Checks every request, builds the command for it, and hands the command to the history."""

    def __init__(self):
        self.doc = Document()
        self.history = History()
        self.clipboard = ""

    def insert(self, text):
        if text == "":
            return False
        self._write(text)
        return True

    def _write(self, replacement):
        sel = self.doc.selection
        start = self.doc.cursor if sel is None else sel.start
        end = self.doc.cursor if sel is None else sel.end
        command = ReplaceRange(start, self.doc.slice(start, end), replacement)
        self.history.run(command, self.doc, Snapshot(start + len(replacement), None))

    def backspace(self):
        if self.doc.selection is not None:
            self._write("")
            return True
        at = self.doc.cursor
        if at == 0:
            return False
        command = ReplaceRange(at - 1, self.doc.slice(at - 1, at), "")
        self.history.run(command, self.doc, Snapshot(at - 1, None))
        return True

    def move(self, offset):
        if offset < 0 or offset > self.doc.length():
            return False
        self.doc.cursor = offset
        self.doc.selection = None
        return True

    def select(self, start, end):
        if start < 0 or start >= end or end > self.doc.length():
            return False
        self.doc.selection = Selection(start, end)
        self.doc.cursor = end
        return True

    def selected(self):
        sel = self.doc.selection
        return "" if sel is None else self.doc.slice(sel.start, sel.end)

    def copy(self):
        if self.doc.selection is None:
            return False
        self.clipboard = self.selected()
        return True

    def cut(self):
        if self.doc.selection is None:
            return False
        self.clipboard = self.selected()
        self._write("")
        return True

    def paste(self):
        if self.clipboard == "":
            return False
        self._write(self.clipboard)
        return True

    def upper(self):
        sel = self.doc.selection
        if sel is None:
            return False
        before = self.selected()
        after = ascii_upper(before)
        if before == after:
            return False
        command = ReplaceRange(sel.start, before, after)
        self.history.run(command, self.doc, Snapshot(self.doc.cursor, sel))
        return True

    def replace_all(self, find, replacement):
        if find == "":
            return 0
        text = self.doc.text()
        starts = []
        at = text.find(find)
        while at >= 0:
            starts.append(at)
            at = text.find(find, at + len(find))
        if not starts:
            return 0
        # Right to left, so every start is still right when its turn comes.
        parts = [ReplaceRange(s, find, replacement) for s in reversed(starts)]
        new_length = len(text) + len(starts) * (len(replacement) - len(find))
        self.history.run(Batch(parts), self.doc, Snapshot(min(self.doc.cursor, new_length), None))
        return len(starts)

    def undo(self):
        return self.history.undo(self.doc)

    def redo(self):
        return self.history.redo(self.doc)
