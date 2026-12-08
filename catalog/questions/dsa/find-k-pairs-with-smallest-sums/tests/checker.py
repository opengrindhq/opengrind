"""Pairs can tie on their sums, so this checks the answer rather than matching one. The answer must hold k pairs,
each one a value from nums1 and a value from nums2 (no more copies of a pair than the lists allow), and the sums
must be exactly the k smallest sums."""
from collections import Counter


def check(args, expected, actual):
    if not isinstance(actual, list) or len(actual) != len(expected):
        return False
    if any(not isinstance(p, list) or len(p) != 2 for p in actual):
        return False
    have1, have2 = Counter(args["nums1"]), Counter(args["nums2"])
    used = Counter((u, v) for u, v in actual)
    if any(count > have1[u] * have2[v] for (u, v), count in used.items()):
        return False
    return sorted(u + v for u, v in actual) == sorted(u + v for u, v in expected)
