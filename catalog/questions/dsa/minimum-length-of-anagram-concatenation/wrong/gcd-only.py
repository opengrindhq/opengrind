from collections import Counter
from math import gcd


def min_anagram_length(s):
    g = 0
    for count in Counter(s).values():
        g = gcd(g, count)
    # Wrong on purpose: assumes the cuts always line up, so only the letter counts matter.
    return len(s) // g
