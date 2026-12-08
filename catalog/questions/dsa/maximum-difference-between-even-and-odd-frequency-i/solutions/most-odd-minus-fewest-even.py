from collections import Counter


def max_difference(s: str) -> int:
    counts = list(Counter(s).values())
    most_odd = max(c for c in counts if c % 2 == 1)
    fewest_even = min(c for c in counts if c % 2 == 0)
    return most_odd - fewest_even
