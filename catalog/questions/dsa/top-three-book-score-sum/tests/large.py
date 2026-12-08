"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_books(rng):
    return {"names": ["book-" + str(i) for i in range(N)], "scores": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]}


def rising_books(rng):
    # Scores climb steadily from the lowest to near the highest value.
    return {"names": ["ledger-" + str(i) for i in range(N)], "scores": [i * 20_000 - 1_000_000_000 for i in range(N)]}


def full_books(rng):
    # Every score at the limit: the largest possible answer, 3 × 10^9.
    return {"names": ["tome-" + str(i) for i in range(N)], "scores": [1_000_000_000] * N}
