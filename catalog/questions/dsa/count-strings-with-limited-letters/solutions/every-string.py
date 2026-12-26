from itertools import product


def count_strings(n: int) -> int:
    total = 0
    for first in 'abc':
        kept = 0  # valid strings that start with this letter
        for rest in map(''.join, product('abc', repeat=n - 1)):
            s = first + rest
            if s.count('b') <= 1 and s.count('c') <= 2:
                kept += 1
        total += kept
    return total % 1000000007
