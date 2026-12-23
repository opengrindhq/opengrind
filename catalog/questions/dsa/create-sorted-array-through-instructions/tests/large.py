"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"instructions": [rng.int(1, 100_000) for _ in range(N)]}


def narrow_values(rng):
    return {"instructions": [rng.int(1, 10) for _ in range(N)]}


def closing_in_values(rng):
    # 1, 100000, 2, 99999, ...: every insert lands in the middle of what is there, so the total is as large as it gets.
    return {"instructions": [i // 2 + 1 if i % 2 == 0 else N - i // 2 for i in range(N)]}


def zigzag_values(rng):
    # Small and large values take turns, so almost every insert sees numbers on both sides.
    return {"instructions": [rng.int(1, 100) if i % 2 == 0 else rng.int(99_901, 100_000) for i in range(N)]}
