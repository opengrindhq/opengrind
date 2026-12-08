from math import isqrt


def repair_cars(ranks: list[int], cars: int) -> int:
    # Try every minute in turn until the mechanics have repaired enough cars.
    minutes = 0
    while sum(isqrt(minutes // rank) for rank in ranks) < cars:
        minutes += 1
    return minutes
