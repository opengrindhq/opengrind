DIRS = {"U": (-1, 0), "D": (1, 0), "L": (0, -1), "R": (0, 1)}


class SnakeGame:
    def __init__(self, width, height, food):
        self.width = width
        self.height = height
        self.food = [tuple(f) for f in food]
        self.next_food = 0
        self.body = [(0, 0)]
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
        eats = self.next_food < len(self.food) and self.food[self.next_food] == (r, c)
        rest = self.body if eats else self.body[:-1]
        if (r, c) in rest:
            self.over = True
            return -1
        self.body = [(r, c)] + rest
        if eats:
            self.next_food += 1
            self.score += 1
        return self.score
