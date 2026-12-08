"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_row(rng):
    nums = [rng.int(0, 100) for _ in range(N)]
    nums[rng.int(0, N - 1)] = 0
    return {"nums": nums}


def mirror_row(rng):
    # Forty-nine values, a zero in the middle, then the same values reversed: the centre zero is balanced.
    half = [rng.int(1, 100) for _ in range(49)]
    return {"nums": half + [0] + half[::-1]}


def limit_row(rng):
    # Every value at the upper limit, with a single zero at the far end.
    return {"nums": [100] * (N - 1) + [0]}
