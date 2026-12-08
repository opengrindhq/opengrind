def _valid_path(path, rows, cols, start, target, length):
    size = rows * cols
    if len(path) != length + 1 or path[0] != start or path[-1] != target:
        return False
    if any(sq < 0 or sq >= size for sq in path):
        return False
    for a, b in zip(path, path[1:]):
        r1, c1 = divmod(a, cols)
        r2, c2 = divmod(b, cols)
        if (abs(r1 - r2), abs(c1 - c2)) not in ((1, 2), (2, 1)):
            return False
    return True


def check(args, expected, actual):
    try:
        calls = args['calls']
        rows, cols = args['inputs'][0]
        start, target = args['inputs'][1]
        i_len = calls.index('shortest_length')
        i_path = calls.index('shortest_path')
        i_all = calls.index('all_shortest_paths')
        want = expected[i_len]
        if actual[i_len] != want:
            return False
        if want < 0:
            if actual[i_path] != [] or actual[i_all] != []:
                return False
        elif not _valid_path(actual[i_path], rows, cols, start, target, want):
            return False
        got_all = sorted(tuple(p) for p in actual[i_all])
        want_all = sorted(tuple(p) for p in expected[i_all])
        return got_all == want_all
    except (TypeError, ValueError, IndexError, KeyError):
        return False
