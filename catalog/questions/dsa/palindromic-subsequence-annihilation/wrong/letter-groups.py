from collections import Counter


def max_removal_score(s: str) -> int:
    # Wrong on purpose: one piece per letter, each holding every copy of that letter.
    return sum(count * count for count in Counter(s).values())
