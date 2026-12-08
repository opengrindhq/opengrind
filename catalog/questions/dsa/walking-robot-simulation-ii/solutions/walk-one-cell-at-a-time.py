class Robot:
    DIRS = [(1, 0), (0, 1), (-1, 0), (0, -1)]  # East, North, West, South: counterclockwise order

    def __init__(self, width, height):
        self.w = width
        self.h = height
        self.x = 0
        self.y = 0
        self.d = 0

    def step(self, num):
        for _ in range(num):
            dx, dy = self.DIRS[self.d]
            if not (0 <= self.x + dx < self.w and 0 <= self.y + dy < self.h):
                self.d = (self.d + 1) % 4
                dx, dy = self.DIRS[self.d]
            self.x += dx
            self.y += dy

    def get_pos(self):
        return [self.x, self.y]

    def get_dir(self):
        return ["East", "North", "West", "South"][self.d]
