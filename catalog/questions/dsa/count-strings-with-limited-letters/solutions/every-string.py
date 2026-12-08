from itertools import product


def count_strings(n: int) -> int:
    total = 0
    for s in product('abc', repeat=n):
        if s.count('b') <= 1 and s.count('c') <= 2:
            total += 1
    return total % 1000000007
