"""Generators for the random and large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def long_chain(rng):
    return {"head": [rng.int(0, 10_000) for _ in range(N)]}


def long_loop(rng):
    return {"head": {"values": [rng.int(0, 10_000) for _ in range(N)], "tailTo": "head[%d]" % rng.int(0, N - 1)}}


def tail_heavy(rng):
    # A long tail with a short loop at the far end: the loop holds between 2 and 6 nodes.
    return {"head": {"values": [rng.int(0, 10_000) for _ in range(N)], "tailTo": "head[%d]" % (N - 1 - rng.int(1, 5))}}


def small_random(rng):
    n = rng.int(2, 12)
    values = [rng.int(0, 10_000) for _ in range(n)]
    if rng.int(0, 1) == 0:
        return {"head": values}
    return {"head": {"values": values, "tailTo": "head[%d]" % rng.int(0, n - 1)}}
