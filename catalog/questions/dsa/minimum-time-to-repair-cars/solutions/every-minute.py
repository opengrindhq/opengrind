from math import isqrt


def repair_cars(ranks: list[int], cars: int) -> int:
    # Try every minute in turn, counting the cars that could be finished by then.
    minutes = 0
    while True:
        # A rank-r mechanic finishes n cars in r * n * n minutes, so n is at most isqrt(minutes // r).
        done = sum(isqrt(minutes // rank) for rank in ranks)
        if done >= cars:
            return minutes
        minutes += 1
