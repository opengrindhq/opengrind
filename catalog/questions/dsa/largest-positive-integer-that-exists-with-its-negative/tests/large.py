"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def pairs_planted(rng):
    # Every chosen value appears with its negative, so the answer is the largest chosen value.
    chosen = [rng.int(1, 1000) for _ in range(500)]
    nums = chosen + [-v for v in chosen]
    rng.shuffle(nums)
    return {"nums": nums}


def all_positive(rng):
    # No negatives at all, so there is no answer.
    return {"nums": [rng.int(1, 1000) for _ in range(1000)]}


def mixed_signs(rng):
    nums = []
    for _ in range(1000):
        v = rng.int(1, 1000)
        if rng.int(0, 1):
            v = -v
        nums.append(v)
    return {"nums": nums}
