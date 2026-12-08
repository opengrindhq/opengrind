"""Random points are not compared to expected values. Each point must lie inside the circle (the rim counts), and the
points must spread over the area evenly. With 400 or more points, three shares must each agree with the area
within five standard deviations: a quarter of the points lie within half the radius, half lie within the radius
divided by the square root of 2, and a quarter lie in the top-right quarter around the centre."""
import math

TOLERANCE = 1e-6


def check(args, expected, actual):
    calls, inputs = args["calls"], args["inputs"]
    if len(actual) != len(calls) or len(inputs) != len(calls):
        return False
    radius, x_center, y_center = inputs[0]
    offsets = []
    for i in range(1, len(calls)):
        if calls[i] != "rand_point":
            return False
        point = actual[i]
        if type(point) is not list or len(point) != 2:
            return False
        x, y = point
        if type(x) not in (int, float) or type(y) not in (int, float):
            return False
        if not (math.isfinite(x) and math.isfinite(y)):
            return False
        dx, dy = x - x_center, y - y_center
        if math.hypot(dx, dy) > radius * (1 + TOLERANCE) + TOLERANCE:
            return False
        offsets.append((dx, dy))
    n = len(offsets)
    if n < 400:
        return True

    def share(inside):
        return sum(1 for dx, dy in offsets if inside(dx, dy)) / n

    checks = [
        (share(lambda dx, dy: math.hypot(dx, dy) <= radius / 2), 0.25),
        (share(lambda dx, dy: math.hypot(dx, dy) <= radius / math.sqrt(2)), 0.5),
        (share(lambda dx, dy: dx > 0 and dy > 0), 0.25),
    ]
    return all(abs(measured - want) <= 5 * math.sqrt(want * (1 - want) / n) for measured, want in checks)
