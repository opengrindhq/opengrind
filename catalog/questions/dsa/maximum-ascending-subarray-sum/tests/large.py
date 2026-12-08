"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100
TOP = 100


def random_row(rng):
    return {"nums": [rng.int(1, TOP) for _ in range(N)]}


def sawtooth_row(rng):
    # Short rising runs one after another, so the best stretch is somewhere in the middle of the row.
    nums = []
    while len(nums) < N:
        length = rng.int(3, 10)
        run = sorted(rng.sample(list(range(1, TOP + 1)), length))
        nums.extend(run)
    return {"nums": nums[:N]}


def rising_row(rng):
    # Every value is bigger than the one before, so the whole row is one stretch.
    return {"nums": [i + 1 for i in range(N)]}
