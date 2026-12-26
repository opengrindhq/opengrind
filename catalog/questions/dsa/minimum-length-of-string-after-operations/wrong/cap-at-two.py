from collections import Counter


def minimum_length(s):
    # Wrong on purpose: keeps two copies of every letter that repeats, but an odd count can fall to one.
    return sum(min(c, 2) for c in Counter(s).values())
