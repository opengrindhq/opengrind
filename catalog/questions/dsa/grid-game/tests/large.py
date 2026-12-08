"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def random_wide(rng):
    return {
        "grid": [
            [rng.int(1, 100_000) for _ in range(N)],
            [rng.int(1, 100_000) for _ in range(N)],
        ]
    }


def all_max(rng):
    return {"grid": [[100_000] * N, [100_000] * N]}


def rising_wide(rng):
    top = [1 + (i * 99_999) // (N - 1) for i in range(N)]
    bottom = [100_001 - t for t in top]
    return {"grid": [top, bottom]}
