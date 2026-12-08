from editor import Editor


class TextEditor:
    """The class the tests call. It only passes calls along to the editor."""

    def __init__(self):
        self.editor = Editor()

    def insert(self, text):
        return self.editor.insert(text)

    def backspace(self):
        return self.editor.backspace()

    def move(self, offset):
        return self.editor.move(offset)

    def text(self):
        return self.editor.doc.text()

    def cursor(self):
        return self.editor.doc.cursor

    def line(self, n):
        return self.editor.doc.line(n)

    def line_count(self):
        return self.editor.doc.line_count()

    def undo(self):
        return self.editor.undo()

    def redo(self):
        return self.editor.redo()

    def select(self, start, end):
        return self.editor.select(start, end)

    def selected(self):
        return self.editor.selected()

    def copy(self):
        return self.editor.copy()

    def cut(self):
        return self.editor.cut()

    def paste(self):
        return self.editor.paste()

    def upper(self):
        return self.editor.upper()

    def replace_all(self, find, replacement):
        return self.editor.replace_all(find, replacement)
