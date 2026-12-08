from math import gcd


def can_measure_water(x: int, y: int, target: int) -> bool:
    # Wrong on purpose: only lets the target be as big as the larger jug, forgetting both jugs can be full together.
    return target <= max(x, y) and target % gcd(x, y) == 0
