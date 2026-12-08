"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)], "threshold": rng.int(1, 1_000_000_000)}


def flat_ones(rng):
    # Every element is 1, so only the whole array clears a threshold just under its length.
    return {"nums": [1] * N, "threshold": N - 1}


def tall_and_short(rng):
    # Tall values alternate with ones: single tall elements already clear the threshold.
    return {"nums": [1_000_000_000 if i % 2 == 0 else 1 for i in range(N)], "threshold": 999_999_999}
