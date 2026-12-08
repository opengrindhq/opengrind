"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_stones(rng):
    return {"stones": [rng.int(-10_000, 10_000) for _ in range(N)]}


def all_at_limit(rng):
    # Every stone is 10,000, the largest value allowed.
    return {"stones": [10_000] * N}


def one_spike(rng):
    # One large stone at the left, then stones that are all negative, so most merges lose score.
    return {"stones": [10_000] + [-rng.int(1, 10_000) for _ in range(N - 1)]}
