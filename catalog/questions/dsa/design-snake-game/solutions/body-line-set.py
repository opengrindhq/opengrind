from collections import deque

DIRS = {"U": (-1, 0), "D": (1, 0), "L": (0, -1), "R": (0, 1)}


class SnakeGame:
    def __init__(self, width, height, food):
        self.width = width
        self.height = height
        self.food = deque(tuple(f) for f in food)
        self.body = deque([(0, 0)])
        self.cells = {(0, 0)}
        self.score = 0
        self.over = False

    def move(self, direction):
        if self.over:
            return -1
        dr, dc = DIRS[direction]
        r, c = self.body[0][0] + dr, self.body[0][1] + dc
        if not (0 <= r < self.height and 0 <= c < self.width):
            self.over = True
            return -1
        eats = bool(self.food) and self.food[0] == (r, c)
        if not eats:
            tail = self.body.pop()
            self.cells.discard(tail)
        if (r, c) in self.cells:
            self.over = True
            return -1
        self.body.appendleft((r, c))
        self.cells.add((r, c))
        if eats:
            self.food.popleft()
            self.score += 1
        return self.score
