"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_digits(rng):
    # A non-zero first digit, then random digits, and a random limit.
    digits = str(rng.int(1, 9)) + "".join(str(rng.int(0, 9)) for _ in range(N - 1))
    return {"s": digits, "k": rng.int(1, 1_000_000_000)}


def all_ones(rng):
    # Every split into 1s and 11s and so on is valid, so the count is huge.
    return {"s": "1" * N, "k": 1_000_000_000}


def tens(rng):
    # Every 0 has to join the 1 before it, so each pair of digits is one number.
    return {"s": "10" * (N // 2), "k": 1_000_000_000}
