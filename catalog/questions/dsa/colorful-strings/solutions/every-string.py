from itertools import product


def count_strings(n: int, r: int, b: int, g: int) -> int:
    total = 0
    for first in "RBG":
        kept = 0  # strings with this first letter that have enough of every letter
        for rest in product("RBG", repeat=n - 1):
            s = (first,) + rest
            if s.count("R") >= r and s.count("B") >= b and s.count("G") >= g:
                kept += 1
        total += kept
    return total
