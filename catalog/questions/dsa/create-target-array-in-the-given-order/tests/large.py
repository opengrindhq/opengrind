"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_inserts(rng):
    nums = [rng.int(0, 100) for _ in range(N)]
    # Position i may be any spot up to i, which keeps every insert valid.
    index = [rng.int(0, i) for i in range(N)]
    return {"nums": nums, "index": index}


def front_heavy(rng):
    # Every value goes to the front, so the target is the input reversed.
    return {"nums": list(range(N)), "index": [0] * N}


def last_heavy(rng):
    # Every value goes to the end, so the target is the input unchanged.
    nums = [rng.int(0, 100) for _ in range(N)]
    return {"nums": nums, "index": list(range(N))}
