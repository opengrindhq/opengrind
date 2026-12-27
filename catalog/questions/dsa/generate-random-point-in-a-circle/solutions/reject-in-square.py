import random


class Solution:
    def __init__(self, radius: float, x_center: float, y_center: float):
        self.radius = radius
        self.x_center = x_center
        self.y_center = y_center

    def rand_point(self) -> list[float]:
        limit = self.radius * self.radius
        while True:
            # A point of the square around the circle, measured from the centre.
            x = random.uniform(-self.radius, self.radius)
            y = random.uniform(-self.radius, self.radius)
            squared = x * x + y * y
            if squared <= limit:
                return [self.x_center + x, self.y_center + y]
