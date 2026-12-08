"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1024


def random_list(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def ascending_list(rng):
    # Rising from 1 to 1024: every pair holds two different numbers, and the winner shifts each round.
    return {"nums": [i + 1 for i in range(N)]}


def limit_mix(rng):
    # Each number is either the smallest or the largest allowed value, chosen at random.
    return {"nums": [1_000_000_000 if rng.int(0, 1) else 1 for _ in range(N)]}
