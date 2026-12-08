"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
TOP = 1_000_000
MID = 500_000


def random_split(rng):
    # Every left value is at most MID and every right value is at least MID, so a good cut always exists.
    k = rng.int(1, N - 1)
    left = [rng.int(0, MID) for _ in range(k)]
    right = [rng.int(MID, TOP) for _ in range(N - k)]
    return {"nums": left + right}


def tail_max(rng):
    # The first values are all below the top value, so only the cut just before the last value is good.
    nums = [rng.int(0, TOP - 1) for _ in range(N - 1)]
    return {"nums": nums + [TOP]}
