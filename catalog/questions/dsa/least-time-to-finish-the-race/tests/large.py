"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_tires(rng):
    # Tires of every kind: first laps and ratios anywhere in their ranges.
    tires = [[rng.int(1, 100_000), rng.int(2, 100_000)] for _ in range(N)]
    return {"tires": tires, "change_time": rng.int(1, 100_000), "num_laps": 1000}


def few_fast_tires(rng):
    # Three tires that double each lap, and a switch that costs about as much as a few early laps.
    tires = [[rng.int(1, 20), 2] for _ in range(3)]
    return {"tires": tires, "change_time": rng.int(50, 200), "num_laps": 1000}


def ratio_at_limit(rng):
    # Every ratio at the top of its range, so only the first lap of each run is affordable.
    tires = [[rng.int(1, 100_000), 100_000] for _ in range(1000)]
    return {"tires": tires, "change_time": 100_000, "num_laps": 1000}
