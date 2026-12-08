def can_measure_water(x: int, y: int, target: int) -> bool:
    # Wrong on purpose: checks the total the jugs can hold and ignores their common factor.
    return target <= x + y
