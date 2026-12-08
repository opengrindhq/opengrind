from collections import Counter


def minimum_length(s):
    # Wrong on purpose: caps each count at two and forgets that an odd count can drop to one.
    return sum(min(c, 2) for c in Counter(s).values())
