from collections import Counter


def min_platforms(arrival: list[int], departure: list[int]) -> int:
    # Wrong on purpose: counts only the trains that arrive in the same minute, and forgets the ones still there.
    return max(Counter(arrival).values())
