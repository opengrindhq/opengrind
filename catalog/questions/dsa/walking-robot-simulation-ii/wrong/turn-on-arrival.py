class Robot:
    # Wrong on purpose: turns as soon as a move reaches the edge, so it already faces the next direction.
    DIRS = [(1, 0), (0, 1), (-1, 0), (0, -1)]  # East, North, West, South
    NAMES = ["East", "North", "West", "South"]

    def __init__(self, width, height):
        self.w = width
        self.h = height
        self.x = 0
        self.y = 0
        self.d = 0

    def _turn_if_blocked(self):
        dx, dy = self.DIRS[self.d]
        if not (0 <= self.x + dx < self.w and 0 <= self.y + dy < self.h):
            self.d = (self.d + 1) % 4

    def step(self, num):
        for _ in range(num):
            self._turn_if_blocked()
            dx, dy = self.DIRS[self.d]
            self.x += dx
            self.y += dy
            self._turn_if_blocked()

    def get_pos(self):
        return [self.x, self.y]

    def get_dir(self):
        return self.NAMES[self.d]
