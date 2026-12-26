from collections import Counter


def minimum_length(s):
    # An odd count ends at one copy, an even count at two.
    return sum(1 if c % 2 == 1 else 2 for c in Counter(s).values())
