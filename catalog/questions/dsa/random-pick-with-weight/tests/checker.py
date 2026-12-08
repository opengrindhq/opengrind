"""Picks are random, so this checks what must hold for any correct solution: every answer is a valid index, one per
call. On a run of 1,000 or more picks, each index's count must be within six standard deviations (plus six, which covers
the small-count tail of an index with a tiny share) of its weight's share, which a fair pick misses with odds far below
10^-8 per index."""
import math


def check(args, expected, actual):
    calls, inputs = args["calls"], args["inputs"]
    if len(actual) != len(calls):
        return False
    weights = inputs[0][0]
    total = sum(weights)
    picks = []
    for i in range(1, len(calls)):
        if calls[i] != "pick_index":
            return False
        v = actual[i]
        if type(v) is not int or not 0 <= v < len(weights):
            return False
        picks.append(v)
    n = len(picks)
    if n >= 1000:
        counts = [0] * len(weights)
        for v in picks:
            counts[v] += 1
        for i, w in enumerate(weights):
            p = w / total
            mean = n * p
            sd = math.sqrt(n * p * (1 - p))
            if abs(counts[i] - mean) > 6 * sd + 6:
                return False
    return True
