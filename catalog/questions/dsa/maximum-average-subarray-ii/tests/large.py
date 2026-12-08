"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_large(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)], "k": rng.int(1, 5_000)}


def spike_at_limit(rng):
    # Every entry is the largest value except the last, so the best run is almost the whole list.
    return {"nums": [10_000] * (N - 1) + [-10_000], "k": 1}


def alternating_large(rng):
    # Big values alternate with big negatives, so the best run is short and sits at a spike.
    return {"nums": [10_000 if i % 2 == 0 else -10_000 for i in range(N)], "k": 2}
