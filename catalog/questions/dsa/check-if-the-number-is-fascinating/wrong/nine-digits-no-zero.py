def is_fascinating(n: int) -> bool:
    # Wrong on purpose: the nine digits are never checked to be all different.
    joined = str(n) + str(2 * n) + str(3 * n)
    return len(joined) == 9 and "0" not in joined
