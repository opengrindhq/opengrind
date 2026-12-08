"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def all_zeros(rng):
    # Every value is 0 and k is at the top of its range: one piece is always the cheapest.
    return {"nums": [0] * N, "k": 1_000_000_000}


def few_values(rng):
    # Only ten distinct values, so almost every value repeats inside any long piece.
    return {"nums": [rng.int(0, 9) for _ in range(N)], "k": 1}


def random_values(rng):
    return {"nums": [rng.int(0, N - 1) for _ in range(N)], "k": rng.int(1, 1_000_000_000)}


def extremes(rng):
    # The largest allowed value next to 0, with k at the top of its range.
    return {"nums": [N - 1 if i % 2 == 0 else 0 for i in range(N)], "k": 1_000_000_000}
