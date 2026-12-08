def mirror_reflection(p: int, q: int) -> int:
    # Wrong on purpose: the parities are read from p and q before they are reduced.
    if p % 2 == 0:
        return 2
    if q % 2 == 0:
        return 0
    return 1
