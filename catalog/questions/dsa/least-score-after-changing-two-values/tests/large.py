"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"values": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def distinct_values(rng):
    return {"values": rng.sample(range(1, 1_000_000_001), N)}


def tight_band(rng):
    # Every value sits in a band 50 wide, so duplicates are common and the answer is small.
    return {"values": [rng.int(500_000_000, 500_000_050) for _ in range(N)]}
