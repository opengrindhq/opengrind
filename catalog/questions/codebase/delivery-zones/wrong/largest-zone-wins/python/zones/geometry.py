"""Plane geometry on the city's map.

A position is a point (x, y): whole metres east and north of the city centre, so west and south
of it are negative. Keeping every coordinate an integer makes every test here exact: cross
products and areas are integers too, and nothing is rounded.
"""
from dataclasses import dataclass


def cross(o, a, b):
    """The turn from o to a to b: above zero for a left turn, below zero for a right turn, and
    zero when the three points are on one line."""
    return (a[0] - o[0]) * (b[1] - o[1]) - (a[1] - o[1]) * (b[0] - o[0])


def on_segment(p, a, b):
    """Whether p lies on the segment from a to b, both ends included."""
    if cross(a, b, p) != 0:
        return False
    return min(a[0], b[0]) <= p[0] <= max(a[0], b[0]) and min(a[1], b[1]) <= p[1] <= max(a[1], b[1])


def twice_area(corners):
    """Twice the area the corners enclose, by the shoelace formula. It is kept doubled so that it
    stays a whole number of square metres."""
    total = 0
    for i in range(len(corners)):
        x1, y1 = corners[i - 1]
        x2, y2 = corners[i]
        total += x1 * y2 - x2 * y1
    return total


@dataclass(frozen=True)
class Box:
    """The smallest upright rectangle around a shape."""

    min_x: int
    min_y: int
    max_x: int
    max_y: int

    @classmethod
    def around(cls, points):
        xs = [x for x, _ in points]
        ys = [y for _, y in points]
        return cls(min(xs), min(ys), max(xs), max(ys))

    @property
    def width(self):
        return self.max_x - self.min_x

    @property
    def height(self):
        return self.max_y - self.min_y

    def contains(self, x, y):
        return self.min_x <= x <= self.max_x and self.min_y <= y <= self.max_y

    def overlaps(self, other):
        return not (
            other.min_x > self.max_x
            or other.max_x < self.min_x
            or other.min_y > self.max_y
            or other.max_y < self.min_y
        )
