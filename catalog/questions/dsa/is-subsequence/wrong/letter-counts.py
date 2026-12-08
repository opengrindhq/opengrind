from collections import Counter


def is_subsequence(s, t):
    # Wrong on purpose: checks that t has enough of each letter, ignoring order.
    need, have = Counter(s), Counter(t)
    return all(have[c] >= k for c, k in need.items())
