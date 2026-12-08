"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_strikes(rng):
    times = sorted(rng.int(0, 10_000_000) for _ in range(N))
    return {"time_series": times, "duration": rng.int(0, 10_000_000)}


def spaced_strikes(rng):
    # Strikes 1000 seconds apart, so the last one lands at 9,999,000, inside the limit.
    return {"time_series": [i * 1000 for i in range(N)], "duration": 1000}
