"""Picks are random, so the answer is checked for validity rather than matched exactly.

The constructor returns nothing (null). Every pick must return an integer from 0 to n - 1 that is not blacklisted. When there are many picks per free value, every free value must come up.
"""


def check(args, expected, actual):
    calls = args["calls"]
    inputs = args["inputs"]
    n = inputs[0][0]
    blacklist = set(inputs[0][1])
    if not isinstance(actual, list) or len(actual) != len(calls):
        return False
    if actual[0] is not None:
        return False
    for call, value in zip(calls[1:], actual[1:]):
        if call != "pick":
            return False
        if isinstance(value, bool) or not isinstance(value, int):
            return False
        if value < 0 or value >= n or value in blacklist:
            return False
    # With far more picks than free values, a fair picker returns every free value at least once
    # (a miss has probability below 1e-10), so one that can never reach some free value fails.
    free = n - len(blacklist)
    picks = len(calls) - 1
    if free * 30 <= picks and len(set(actual[1:])) != free:
        return False
    return True
