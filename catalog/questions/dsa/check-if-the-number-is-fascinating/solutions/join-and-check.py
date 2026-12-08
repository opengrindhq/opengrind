def is_fascinating(n: int) -> bool:
    joined = str(n) + str(2 * n) + str(3 * n)
    return len(joined) == 9 and "0" not in joined and len(set(joined)) == 9
