def is_fascinating(n: int) -> bool:
    # Wrong on purpose: nine different digits are accepted even if one of them is 0.
    joined = str(n) + str(2 * n) + str(3 * n)
    return len(joined) == 9 and len(set(joined)) == 9
