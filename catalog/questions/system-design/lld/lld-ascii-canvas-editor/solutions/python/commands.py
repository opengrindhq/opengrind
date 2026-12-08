class AddShape:
    """Puts a shape in the drawing under its id, and takes it out again to revert."""

    def __init__(self, shape_id, shape):
        self.shape_id = shape_id
        self.shape = shape

    def apply(self, canvas):
        canvas.put(self.shape_id, self.shape)

    def revert(self, canvas):
        canvas.take(self.shape_id)


class RemoveShape:
    """Takes a shape out of the drawing, and puts it back under the same id to revert."""

    def __init__(self, shape_id, shape):
        self.shape_id = shape_id
        self.shape = shape

    def apply(self, canvas):
        canvas.take(self.shape_id)

    def revert(self, canvas):
        canvas.put(self.shape_id, self.shape)


class MoveShape:
    """Shifts a shape, and shifts it back by the opposite amounts to revert."""

    def __init__(self, shape_id, dx, dy):
        self.shape_id = shape_id
        self.dx = dx
        self.dy = dy

    def apply(self, canvas):
        self._shift(canvas, self.dx, self.dy)

    def revert(self, canvas):
        self._shift(canvas, -self.dx, -self.dy)

    def _shift(self, canvas, dx, dy):
        canvas.put(self.shape_id, canvas.get(self.shape_id).moved(dx, dy))
