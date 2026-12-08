import math


def min_speed_on_time(dist: list[int], hour: float) -> int:
    # Wrong on purpose: adds the ride lengths and never waits for a whole hour.
    speed = math.ceil(sum(dist) / hour)
    return speed if speed <= 10**7 else -1
