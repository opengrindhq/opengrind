from canvas import Canvas
from commands import AddShape, MoveShape, RemoveShape
from history import History


class Editor:
    """Turns each request into a command, and answers with the sentinel the request calls for."""

    def __init__(self, width, height):
        self.canvas = Canvas(width, height)
        self.history = History(self.canvas)

    def add(self, shape):
        if shape is None:
            return -1
        shape_id = self.canvas.new_id()
        self.history.run(AddShape(shape_id, shape))
        return shape_id

    def render(self):
        return self.canvas.render()

    def undo(self):
        return self.history.undo()

    def redo(self):
        return self.history.redo()

    def select(self, x, y):
        return self.canvas.hit(x, y)

    def move(self, shape_id, dx, dy):
        if self.canvas.get(shape_id) is None or (dx == 0 and dy == 0):
            return False
        self.history.run(MoveShape(shape_id, dx, dy))
        return True

    def remove(self, shape_id):
        shape = self.canvas.get(shape_id)
        if shape is None:
            return False
        self.history.run(RemoveShape(shape_id, shape))
        return True
