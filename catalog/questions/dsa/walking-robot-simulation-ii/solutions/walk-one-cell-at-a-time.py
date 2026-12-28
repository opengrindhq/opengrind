class Robot:
    DIRS = [(1, 0), (0, 1), (-1, 0), (0, -1)]  # East, North, West, South: counterclockwise order
    NAMES = ["East", "North", "West", "South"]

    def __init__(self, width, height):
        self.w = width
        self.h = height
        self.x = 0
        self.y = 0
        self.d = 0

    def step(self, num):
        for _ in range(num):
            dx, dy = self.DIRS[self.d]
            ahead_x = self.x + dx
            ahead_y = self.y + dy
            if not (0 <= ahead_x < self.w and 0 <= ahead_y < self.h):
                self.d = (self.d + 1) % 4  # blocked: turn, then take the step the new way
                dx, dy = self.DIRS[self.d]
            self.x += dx
            self.y += dy

    def get_pos(self):
        return [self.x, self.y]

    def get_dir(self):
        return self.NAMES[self.d]
