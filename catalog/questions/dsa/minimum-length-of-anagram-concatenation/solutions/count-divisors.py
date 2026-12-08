from collections import Counter
from math import gcd


def min_anagram_length(s):
    n = len(s)
    # Every piece holds the same letters, so the piece count divides each letter's total.
    g = 0
    for count in Counter(s).values():
        g = gcd(g, count)
    # Try the most pieces first: that gives the shortest t, and the first match is the answer.
    for pieces in range(g, 0, -1):
        if g % pieces:
            continue
        length = n // pieces
        first = Counter(s[:length])
        if all(Counter(s[i:i + length]) == first for i in range(length, n, length)):
            return length
    return n
