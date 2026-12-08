def judge_square_sum(c: int) -> bool:
    # Wrong on purpose: only checks whether c is itself a square, as if one of the two squares were always zero.
    return int(c ** 0.5) ** 2 == c
