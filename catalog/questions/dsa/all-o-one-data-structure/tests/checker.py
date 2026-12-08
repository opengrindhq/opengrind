def check(args, expected, actual):
    # Any key with the highest (or lowest) count is right, so replay the calls and test each answer.
    calls, inputs = args["calls"], args["inputs"]
    if len(actual) != len(calls):
        return False
    counts = {}
    for i in range(1, len(calls)):
        name = calls[i]
        key = inputs[i][0] if inputs[i] else None
        got = actual[i]
        if name == "inc":
            counts[key] = counts.get(key, 0) + 1
            ok = got is None
        elif name == "dec":
            counts[key] -= 1
            if counts[key] == 0:
                del counts[key]
            ok = got is None
        elif name == "get_max_key":
            ok = got == "" if not counts else got in counts and counts[got] == max(counts.values())
        elif name == "get_min_key":
            ok = got == "" if not counts else got in counts and counts[got] == min(counts.values())
        else:
            return False
        if not ok:
            return False
    return True
