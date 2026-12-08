"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30_000


def random_bits(rng):
    # About one element in ten is a 1, with a random goal near the typical sums.
    nums = [1 if rng.int(0, 9) == 0 else 0 for _ in range(N)]
    return {"nums": nums, "goal": rng.int(0, 60)}


def all_zeros(rng):
    # Every stretch sums to zero, so the answer is the largest one possible: N times (N + 1) / 2.
    return {"nums": [0] * N, "goal": 0}


def alternating(rng):
    return {"nums": [i % 2 for i in range(N)], "goal": 15_000}
