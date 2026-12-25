def mirror_reflection(p: int, q: int) -> int:
    # Euclid's algorithm: the leftover of each division replaces the larger number.
    common = p
    rest = q
    while rest != 0:
        leftover = common % rest
        common = rest
        rest = leftover
    # The reduced counts are the trips across and the rooms up to the first corner.
    across = p // common
    up = q // common
    if across % 2 == 0:
        return 2
    if up % 2 == 0:
        return 0
    return 1
