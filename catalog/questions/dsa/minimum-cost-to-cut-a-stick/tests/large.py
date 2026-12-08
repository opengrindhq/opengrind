"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1_000_000


def large_random(rng):
    return {"n": N, "cuts": rng.sample(range(1, N), 100)}


def large_balanced(rng):
    # 100 cuts spaced 10,000 apart, starting at 1, so no piece is much longer than another.
    return {"n": N, "cuts": [i * 10_000 + 1 for i in range(100)]}


def large_skewed(rng):
    # All 100 cuts sit in the first 200 units, so one long piece holds almost the whole stick.
    return {"n": N, "cuts": rng.sample(range(1, 201), 100)}
