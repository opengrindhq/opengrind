import math


def strip_sum(a: float, b: float, strips: int) -> float:
    width = 2 * a / strips
    # (2i + 1) / strips - 1 is how far along strip i's middle is: -1 at the left tip, 0 at the centre, 1 at the right tip.
    heights = sum(2 * b * math.sqrt(1 - ((2 * i + 1) / strips - 1) ** 2) for i in range(strips))
    return width * heights


def area_of_ellipse(a: float, b: float) -> float:
    strips = 4
    area = strip_sum(a, b, strips)
    change = area
    limit = area * 1e-6
    while change > limit:
        strips *= 4
        finer = strip_sum(a, b, strips)
        change = abs(area - finer)
        area = finer
        limit = area * 1e-6
    return area
