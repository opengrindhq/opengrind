def is_reachable(target_x: int, target_y: int) -> bool:
    a = target_x
    b = target_y
    while b != 0:
        left = a % b
        a = b
        b = left
    shared = a
    return (shared & (shared - 1)) == 0
