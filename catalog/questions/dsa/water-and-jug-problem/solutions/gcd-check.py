def can_measure_water(x: int, y: int, target: int) -> bool:
    if target > x + y:
        return False
    a, b = x, y
    while b:
        left = a % b
        a, b = b, left
    over = target % a
    return over == 0
