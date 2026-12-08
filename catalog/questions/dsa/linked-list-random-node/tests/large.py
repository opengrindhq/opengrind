"""Generators for the long call runs and the large tests. Each takes the harness's seeded `rng` and returns the
arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def _run(head, count):
    # The constructor gets the list, then `count` calls to get_random follow.
    return {"calls": ["Solution"] + ["get_random"] * count, "inputs": [[head]] + [[] for _ in range(count)]}


def one_node_60(rng):
    return _run([7], 60)


def two_node_100(rng):
    return _run([8, 3], 100)


def three_node_200(rng):
    return _run([4, 9, 2], 200)


def zero_run_200(rng):
    return _run([0, 0, 0, 1, 0], 200)


def four_node_30(rng):
    return _run([6, 6, 6, 6], 30)


def negatives_50(rng):
    return _run([-3, -1, -10, 0, 5], 50)


def extremes_150(rng):
    return _run([-10000, 10000, 0], 150)


def ten_node_400(rng):
    return _run(list(range(1, 11)), 400)


def wide_100(rng):
    return _run([-10000, -2500, 2500, 10000], 100)


def max_random(rng):
    return _run([rng.int(-10000, 10000) for _ in range(N)], N)


def max_duplicates(rng):
    return _run([rng.int(-3, 3) for _ in range(N)], N)


def max_extremes(rng):
    return _run([rng.int(0, 1) * 20000 - 10000 for _ in range(N)], N)
