"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def _distinct(rng):
    return rng.sample(range(-1000, 1001), N)


def big_first(rng):
    return {"head": _distinct(rng), "node": "head[0]"}


def big_random(rng):
    return {"head": _distinct(rng), "node": f"head[{rng.int(0, N - 2)}]"}


def big_second_last(rng):
    return {"head": _distinct(rng), "node": f"head[{N - 2}]"}
