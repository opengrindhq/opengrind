def can_measure_water(x: int, y: int, target: int) -> bool:
    in_x, in_y = 0, 0
    total = 0
    while total < x + y:
        if in_x == 0:
            in_x = x  # jug x is empty: fill it
        else:
            in_y = 0  # water was left in jug x, so jug y is full: empty it
        total = in_x + in_y
        if total == target:
            return True
        poured = min(in_x, y - in_y)
        in_x -= poured
        in_y += poured
    return False
