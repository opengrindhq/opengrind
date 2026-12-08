from editor import Editor
from shapes import Box, Line, Text


class CanvasEditor:
    """The class the tests call. It only passes calls along to the editor."""

    def __init__(self, width, height):
        self.editor = Editor(width, height)

    def add_box(self, x, y, w, h):
        return self.editor.add(Box.of(x, y, w, h))

    def add_line(self, x1, y1, x2, y2):
        return self.editor.add(Line.of(x1, y1, x2, y2))

    def add_text(self, x, y, text):
        return self.editor.add(Text.of(x, y, text))

    def render(self):
        return self.editor.render()

    def undo(self):
        return self.editor.undo()

    def redo(self):
        return self.editor.redo()

    def select(self, x, y):
        return self.editor.select(x, y)

    def move(self, shape, dx, dy):
        return self.editor.move(shape, dx, dy)

    def remove_shape(self, shape):
        return self.editor.remove(shape)
