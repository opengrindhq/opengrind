"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000
K = 1_000_000_000
MAX_VALUE = 1_000_000_000


def random_values(rng):
    return {
        "nums": [rng.int(1, MAX_VALUE) for _ in range(N)],
        "k": K,
        "multiplier": rng.int(2, 1_000_000),
    }


def ones_and_spike(rng):
    # Every 1 has to climb past the largest value before the rounds can start, so the set-up phase is long.
    return {"nums": [1] * (N - 1) + [MAX_VALUE], "k": K, "multiplier": 2}


def all_ones(rng):
    return {"nums": [1] * N, "k": K, "multiplier": rng.int(2, 1_000)}
