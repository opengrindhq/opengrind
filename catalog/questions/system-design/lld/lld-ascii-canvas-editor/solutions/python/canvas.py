class Canvas:
    """The drawing: shapes by id, drawn lowest id first, on a grid of a fixed size."""

    def __init__(self, width, height):
        self.width = width
        self.height = height
        self.shapes = {}
        self.last_id = 0

    def new_id(self):
        self.last_id += 1
        return self.last_id

    def put(self, shape_id, shape):
        self.shapes[shape_id] = shape

    def take(self, shape_id):
        return self.shapes.pop(shape_id, None)

    def get(self, shape_id):
        return self.shapes.get(shape_id)

    def hit(self, x, y):
        if not (0 <= x < self.width and 0 <= y < self.height):
            return 0
        for shape_id in sorted(self.shapes, reverse=True):
            if self.shapes[shape_id].covers(x, y):
                return shape_id
        return 0

    def render(self):
        if self.width < 1 or self.height < 1:
            return []
        grid = [[" "] * self.width for _ in range(self.height)]
        for shape_id in sorted(self.shapes):
            for cell in self.shapes[shape_id].cells():
                if 0 <= cell.x < self.width and 0 <= cell.y < self.height:
                    grid[cell.y][cell.x] = cell.ch
        return ["".join(row) for row in grid]
