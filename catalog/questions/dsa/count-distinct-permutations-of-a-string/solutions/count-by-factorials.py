from math import factorial


def count_distinct_permutations(s: str) -> int:
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    result = factorial(len(s))
    for k in counts.values():
        result //= factorial(k)
    return result
