"""shuffle is random, so its answers are not compared to expected. Each shuffle must return a rearrangement of the
array, and reset must return the array in its original order. When 200 or more shuffles run on an array of 3 or
fewer values, every order must appear at least once: a fair shuffle misses one of six orders with odds near 10^-15.
When 5,000 or more shuffles run on exactly 3 values, the counts of the six orders must also be even: a chi-square
statistic above 40 (five degrees of freedom) is rejected. A fair shuffle exceeds 40 with odds near 10^-7; a shuffle
that picks from the whole range at every step scores about 120."""
from math import factorial


def check(args, expected, actual):
    calls, inputs = args["calls"], args["inputs"]
    if len(actual) != len(calls):
        return False
    original = list(inputs[0][0])
    seen, shuffles, orders = set(), 0, []
    for i in range(1, len(calls)):
        name = calls[i]
        if name == "reset":
            if actual[i] != original:
                return False
        elif name == "shuffle":
            out = actual[i]
            if type(out) is not list or sorted(out) != sorted(original):
                return False
            seen.add(tuple(out))
            orders.append(tuple(out))
            shuffles += 1
        else:
            return False
    if len(original) <= 3 and shuffles >= 200 and len(seen) < factorial(len(original)):
        return False
    if len(original) == 3 and shuffles >= 5000:
        total = {}
        for order in orders:
            total[order] = total.get(order, 0) + 1
        want = shuffles / 6
        if sum((c - want) ** 2 / want for c in total.values()) > 40:
            return False
    return True
