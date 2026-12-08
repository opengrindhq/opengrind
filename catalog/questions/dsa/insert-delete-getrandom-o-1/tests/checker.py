"""insert and remove have one right answer each, so they must match a plain set. get_random can return any
value in the set at that moment, so it must be a value that is present. Constructor entries are not checked.
Fairness is checked on long runs: when 100 or more get_random calls follow one another with no change to a set of
5 values or fewer, every value must come back at least once (a fair pick misses one with odds below 10^-9)."""


def check(args, expected, actual):
    calls, inputs = args["calls"], args["inputs"]
    if len(actual) != len(calls):
        return False
    members = set()
    run_seen, run_len = set(), 0
    for i in range(1, len(calls)):
        name = calls[i]
        value = inputs[i][0] if inputs[i] else None
        if name == "insert":
            want = value not in members
            members.add(value)
        elif name == "remove":
            want = value in members
            members.discard(value)
        elif name == "get_random":
            if not members or type(actual[i]) is not int or actual[i] not in members:
                return False
            run_seen.add(actual[i])
            run_len += 1
            if run_len >= 100 and len(members) <= 5 and len(run_seen) < len(members):
                return False
            continue
        else:
            return False
        run_seen, run_len = set(), 0
        if actual[i] is not want:
            return False
    return True
