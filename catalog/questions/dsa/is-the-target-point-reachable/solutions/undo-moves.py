def is_reachable(target_x: int, target_y: int) -> bool:
    x = target_x
    y = target_y
    while x > 1 or y > 1:
        if x % 2 == 0:
            x //= 2
        elif y % 2 == 0:
            y //= 2
        elif x == y:
            return False
        elif x > y:
            x += y
        else:
            y += x
    return True
