def repair_cars(ranks: list[int], cars: int) -> int:
    # Wrong on purpose: the fastest mechanic repairs every car, and the others sit idle.
    return min(ranks) * cars * cars
