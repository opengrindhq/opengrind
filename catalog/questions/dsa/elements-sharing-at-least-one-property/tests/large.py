"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def _ids(rng):
    # Distinct ids from 1 to 10^9, shuffled so the input is not sorted by id.
    ids = [i * 9973 + 1 for i in range(N)]
    rng.shuffle(ids)
    return ids


def random_big(rng):
    ids = _ids(rng)
    return {"elements": [[ids[i], rng.int(0, 50_000), rng.int(0, 50_000), rng.int(0, 50_000)] for i in range(N)]}


def sparse_big(rng):
    ids = _ids(rng)
    return {"elements": [[ids[i], rng.int(0, 1_000_000_000), rng.int(0, 1_000_000_000), rng.int(0, 1_000_000_000)] for i in range(N)]}


def same_big(rng):
    ids = _ids(rng)
    return {"elements": [[ids[i], 1_000_000_000, 1_000_000_000, 1_000_000_000] for i in range(N)]}
