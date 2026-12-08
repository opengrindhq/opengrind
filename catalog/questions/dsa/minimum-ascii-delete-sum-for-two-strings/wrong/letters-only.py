from collections import Counter


def minimum_delete_sum(s1: str, s2: str) -> int:
    # Wrong on purpose: compares only how many of each letter there are, ignoring their order.
    a, b = Counter(s1), Counter(s2)
    return sum(ord(c) * abs(a[c] - b[c]) for c in set(a) | set(b))
