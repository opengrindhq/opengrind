"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_chapters(rng):
    return {"chapters": [rng.int(1, 10_000) for _ in range(N)], "limit": rng.int(10_000, 1_000_000), "days": rng.int(1, 100_000)}


def borderline_chapters(rng):
    # The limit equals the largest chapter size, so every chapter fits and the day count lands near the answer.
    return {"chapters": [rng.int(1, 10_000) for _ in range(N)], "limit": 10_000, "days": rng.int(60_000, 75_000)}


def full_chapters(rng):
    # Every chapter at the limit, with a huge daily limit: the largest possible total.
    return {"chapters": [10_000] * N, "limit": 1_000_000_000, "days": 1}
