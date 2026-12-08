def check(args, expected, actual):
    source = args["source"]
    target = args["target"]
    if sorted(source) != sorted(target):
        return actual == []
    if source == target:
        return actual == [source]
    if not actual or actual[0] != source or actual[-1] != target:
        return False
    for prev, nxt in zip(actual, actual[1:]):
        if len(prev) != len(nxt):
            return False
        diff = [k for k in range(len(prev)) if prev[k] != nxt[k]]
        if len(diff) != 2 or diff[1] != diff[0] + 1:
            return False
        i = diff[0]
        if prev[i] != nxt[i + 1] or prev[i + 1] != nxt[i]:
            return False
    return True
