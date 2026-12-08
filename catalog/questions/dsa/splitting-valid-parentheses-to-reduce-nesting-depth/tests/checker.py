def depth_of(chars):
    open_now = deepest = 0
    for c in chars:
        open_now += 1 if c == "(" else -1
        if open_now < 0:
            return None
        deepest = max(deepest, open_now)
    return deepest if open_now == 0 else None


def check(args, expected, actual):
    seq = args["seq"]
    if not isinstance(actual, list) or len(actual) != len(seq):
        return False
    if any(g not in (0, 1) for g in actual):
        return False

    def worst_depth(answer):
        groups = ([], [])
        for c, g in zip(seq, answer):
            groups[g].append(c)
        depths = [depth_of(groups[0]), depth_of(groups[1])]
        return None if None in depths else max(depths)

    got = worst_depth(actual)
    return got is not None and got == worst_depth(expected)
