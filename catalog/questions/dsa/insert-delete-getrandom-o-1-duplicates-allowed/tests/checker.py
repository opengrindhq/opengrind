"""insert returns true only when no copy was there, and remove returns true only when a copy was there, so both
must match a counter of copies. get_random can return any value that has a copy at that moment. Constructor
entries are not checked.

Fairness is checked on long runs: when 400 or more get_random calls follow one another with no change to a
multiset of six copies or fewer, each value must come up within 0.12 of its share of the copies. A fair pick
misses that by more than about five standard deviations with negligible odds."""
from collections import Counter

RUN = 400
SPREAD = 0.12
MAX_COPIES = 6


def _fair(run, copies, total):
    seen = Counter(run)
    for value, have in copies.items():
        if have and abs(seen[value] / len(run) - have / total) > SPREAD:
            return False
    return True


def check(args, expected, actual):
    calls, inputs = args["calls"], args["inputs"]
    if len(actual) != len(calls):
        return False
    copies = Counter()
    total = 0
    run = []
    for i in range(1, len(calls)):
        name = calls[i]
        value = inputs[i][0] if inputs[i] else None
        if name == "get_random":
            if total == 0 or type(actual[i]) is not int or copies[actual[i]] == 0:
                return False
            run.append(actual[i])
            continue
        if len(run) >= RUN and total <= MAX_COPIES and not _fair(run, copies, total):
            return False
        run = []
        if name == "insert":
            want = copies[value] == 0
            copies[value] += 1
            total += 1
        elif name == "remove":
            want = copies[value] > 0
            if want:
                copies[value] -= 1
                total -= 1
        else:
            return False
        if actual[i] is not want:
            return False
    return not (len(run) >= RUN and total <= MAX_COPIES and not _fair(run, copies, total))
