import math
import random


class Solution:
    def __init__(self, radius: float, x_center: float, y_center: float):
        self.radius = radius
        self.x_center = x_center
        self.y_center = y_center

    def rand_point(self) -> list[float]:
        # Wrong on purpose: the distance is uniform, so the thin rings near the middle get too much weight.
        distance = self.radius * random.random()
        angle = 2 * math.pi * random.random()
        return [self.x_center + distance * math.cos(angle), self.y_center + distance * math.sin(angle)]
