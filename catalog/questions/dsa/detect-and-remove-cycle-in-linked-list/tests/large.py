"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def large_random_cycle(rng):
    values = [rng.int(-10_000, 10_000) for _ in range(N)]
    return {"values": values, "pos": rng.int(0, N - 2)}


def large_whole_loop(rng):
    # Non-decreasing values from -10000 to 9999; the last node links back to the head, so one loop holds every node.
    return {"values": [i * 20_000 // N - 10_000 for i in range(N)], "pos": 0}


def large_no_loop(rng):
    values = [rng.int(-10_000, 10_000) for _ in range(N)]
    return {"values": values, "pos": -1}


def large_self_loop(rng):
    values = [rng.int(-10_000, 10_000) for _ in range(N)]
    return {"values": values, "pos": N - 1}
