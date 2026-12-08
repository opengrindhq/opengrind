"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_big(rng):
    return {"card_points": [rng.int(1, 10_000) for _ in range(N)], "k": rng.int(40_000, 60_000)}


def full_take(rng):
    # Every card at the limit and every card taken: the largest possible score, 10^9.
    return {"card_points": [10_000] * N, "k": N}


def rising_big(rng):
    # Points rise steadily from 1 to 10,000, so the best split is not an obvious end.
    return {"card_points": [i * 10_000 // N + 1 for i in range(N)], "k": 50_000}
