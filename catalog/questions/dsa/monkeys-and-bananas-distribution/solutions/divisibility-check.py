def can_split(k: int, n: int) -> bool:
    if n < 2:
        return False
    if k % n != 0:
        return False
    return k // n >= 2
