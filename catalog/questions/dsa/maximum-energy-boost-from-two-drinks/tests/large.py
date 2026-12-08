"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_drinks(rng):
    return {
        "energy_drink_a": [rng.int(1, 100_000) for _ in range(N)],
        "energy_drink_b": [rng.int(1, 100_000) for _ in range(N)],
    }


def full_drinks(rng):
    # Every boost at the limit: the largest possible answer, 100,000 × 100,000.
    return {"energy_drink_a": [100_000] * N, "energy_drink_b": [100_000] * N}


def zigzag_drinks(rng):
    # The strong drink alternates every hour, so each switch costs an hour of a big boost.
    return {
        "energy_drink_a": [100_000 if i % 2 == 0 else 1 for i in range(N)],
        "energy_drink_b": [1 if i % 2 == 0 else 100_000 for i in range(N)],
    }


def block_drinks(rng):
    # Blocks of 5,000 hours: one drink is strong in each block and the other is weak.
    return {
        "energy_drink_a": [rng.int(50_000, 100_000) if (i // 5_000) % 2 == 0 else rng.int(1, 100) for i in range(N)],
        "energy_drink_b": [rng.int(1, 100) if (i // 5_000) % 2 == 0 else rng.int(50_000, 100_000) for i in range(N)],
    }
