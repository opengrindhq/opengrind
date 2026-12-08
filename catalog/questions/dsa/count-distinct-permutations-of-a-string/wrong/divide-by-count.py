from math import factorial


def count_distinct_permutations(s: str) -> int:
    # Wrong on purpose: divides by each letter's count instead of that count's factorial.
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    result = factorial(len(s))
    for k in counts.values():
        result //= k
    return result
