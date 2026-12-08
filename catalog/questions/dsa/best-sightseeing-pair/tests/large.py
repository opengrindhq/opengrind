"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def random_spots(rng):
    return {"values": [rng.int(1, 1000) for _ in range(N)]}


def rising_spots(rng):
    return {"values": [1 + i * 999 // (N - 1) for i in range(N)]}


def flat_spots(rng):
    return {"values": [1000] * N}
