def mirror_reflection(p: int, q: int) -> int:
    # Let the beam run straight on through copies of the room, one trip across at a time, until it lands on a corner.
    across = 1
    height = q
    while height % p != 0:
        across += 1
        height = across * q
    up = height // p
    east = across % 2 == 1
    north = up % 2 == 1
    if east and north:
        return 1
    if east:
        return 0
    return 2
