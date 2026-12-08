CALLS = ['KnightRoutes', 'shortest_length', 'shortest_path', 'all_shortest_paths']


def _case(rows, cols, start, target):
    pair = [start, target]
    return {'calls': CALLS, 'inputs': [[rows, cols], pair, pair, pair]}


def random_board(rng):
    rows = rng.int(3, 8)
    cols = rng.int(3, 8)
    return _case(rows, cols, rng.int(0, rows * cols - 1), rng.int(0, rows * cols - 1))


def large_random_a(rng):
    start = rng.int(0, 63)
    target = rng.int(0, 63)
    if (start, target) in ((0, 63), (63, 0), (7, 56)):
        target = (target + 1) % 64
    return _case(8, 8, start, target)


def large_random_b(rng):
    start = rng.int(0, 7)
    target = rng.int(56, 63)
    if (start, target) in ((0, 63), (7, 56)):
        target -= 1
    return _case(8, 8, start, target)
