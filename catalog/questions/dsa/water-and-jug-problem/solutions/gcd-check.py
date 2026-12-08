def can_measure_water(x: int, y: int, target: int) -> bool:
    if target > x + y:
        return False
    a, b = x, y
    while b:
        a, b = b, a % b
    return target % a == 0
