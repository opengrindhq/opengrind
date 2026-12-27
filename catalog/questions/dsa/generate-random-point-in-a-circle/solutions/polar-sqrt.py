import math
import random


class Solution:
    def __init__(self, radius: float, x_center: float, y_center: float):
        self.radius = radius
        self.x_center = x_center
        self.y_center = y_center

    def rand_point(self) -> list[float]:
        # The share of the circle's area that lies nearer the centre than this point.
        share = random.random()
        distance = self.radius * math.sqrt(share)
        angle = 2 * math.pi * random.random()
        return [self.x_center + distance * math.cos(angle), self.y_center + distance * math.sin(angle)]
