"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_spread(rng):
    return {"position": rng.sample(range(1, 1_000_000_001), N), "m": rng.int(2, N)}


def random_pair(rng):
    return {"position": rng.sample(range(1, 1_000_000_001), N), "m": 2}


def even_steps(rng):
    spots = [7 * i + 1 for i in range(N)]
    rng.shuffle(spots)
    return {"position": spots, "m": N}
