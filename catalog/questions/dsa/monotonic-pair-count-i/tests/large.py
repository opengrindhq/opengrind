"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 2000


def random_row(rng):
    # Random values in falling order: the second part is free to fall, so many pairs survive.
    nums = [rng.int(1, 50) for _ in range(N)]
    nums.sort(reverse=True)
    return {"nums": nums}


def ramp_row(rng):
    # Sorted values: the second part can only fall, so the first part has room to climb.
    nums = [rng.int(1, 50) for _ in range(N)]
    nums.sort()
    return {"nums": nums}


def flat_row(rng):
    return {"nums": [50] * N}
