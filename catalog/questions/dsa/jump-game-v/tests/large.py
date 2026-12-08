"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_row(rng):
    return {"arr": [rng.int(1, 100_000) for _ in range(N)], "d": rng.int(1, N)}


def long_decline(rng):
    # Strictly falling from 100,000 downward: from the first spot every other spot is reachable.
    return {"arr": [100_000 - 99 * i for i in range(N)], "d": N}


def zigzag_row(rng):
    # Tall spots (high) and short spots (low) alternate, with the limit values at the two ends.
    arr = [rng.int(60_000, 100_000) if i % 2 == 0 else rng.int(1, 40_000) for i in range(N)]
    arr[0] = 100_000
    arr[1] = 1
    return {"arr": arr, "d": N}
