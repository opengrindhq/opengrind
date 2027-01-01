from math import comb


def count_strings(n: int, r: int, b: int, g: int) -> int:
    # Wrong on purpose: a string is counted once for every choice of which letters fill the minimums.
    spare = n - r - b - g
    return comb(n, r) * comb(n - r, b) * comb(n - r - b, g) * 3 ** spare
