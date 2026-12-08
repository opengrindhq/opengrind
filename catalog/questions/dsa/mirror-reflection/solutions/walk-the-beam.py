def mirror_reflection(p: int, q: int) -> int:
    # Walk the unfolded beam one room width at a time until it lands on a corner.
    across = 1
    while (across * q) % p != 0:
        across += 1
    up = across * q // p
    east = across % 2 == 1
    north = up % 2 == 1
    if east and north:
        return 1
    if east:
        return 0
    return 2
