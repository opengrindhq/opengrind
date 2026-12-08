"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 100_000
TOP = 1_000_000


def random_case(rng):
    return {"nums": [rng.int(0, TOP) for _ in range(N)], "k": rng.int(0, TOP)}


def same_value(rng):
    return {"nums": [TOP] * N, "k": 999_999}


def paired_values(rng):
    nums = []
    for _ in range(N // 2):
        v = rng.int(0, TOP)
        nums.extend([v, v])
    return {"nums": nums, "k": rng.int(0, TOP)}
