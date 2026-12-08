def can_split(k: int, n: int) -> bool:
    # Wrong on purpose: forgets that each monkey must get more than one banana.
    return n >= 2 and k % n == 0
