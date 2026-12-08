from collections import Counter


def minimum_length(s):
    # A letter with an odd count keeps one copy, and one with an even count keeps two.
    return sum(1 if c % 2 == 1 else 2 for c in Counter(s).values())
