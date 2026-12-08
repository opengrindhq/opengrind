"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def big_loop(rng):
    values = [rng.int(-100_000, 100_000) for _ in range(N)]
    return {"head": {"values": values, "tailTo": f"head[{rng.int(0, N - 1)}]"}}


def big_no_loop(rng):
    return {"head": [rng.int(-100_000, 100_000) for _ in range(N)]}


def big_duplicates(rng):
    values = [rng.int(0, 4) for _ in range(N)]
    return {"head": {"values": values, "tailTo": f"head[{rng.int(0, N - 1)}]"}}
