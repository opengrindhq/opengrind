from collections import Counter


def max_difference(s: str) -> int:
    # Wrong on purpose: takes the most common letter minus the least common one, ignoring parity.
    counts = Counter(s).values()
    return max(counts) - min(counts)
