from math import factorial


def count_distinct_permutations(s: str) -> int:
    counts = {}
    for c in s:
        counts[c] = counts.get(c, 0) + 1
    result = factorial(len(s))  # every ordering, as if all the letters differed
    for ch, k in counts.items():
        repeats = factorial(k)  # the ways the k copies of ch can trade places
        result //= repeats
    return result
