"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def spaced_ones(rng):
    # Ones are 3 to 8 places apart, so every gap has at least 2 zeros.
    nums = [0] * N
    pos = rng.int(0, 2)
    while pos < N:
        nums[pos] = 1
        pos += rng.int(3, 8)
    return {"nums": nums, "k": 2}


def random_bits(rng):
    return {"nums": [rng.int(0, 1) for _ in range(N)], "k": 1}


def one_bad_gap(rng):
    # Ones every 10 places, then two 1s side by side in the middle.
    nums = [0] * N
    for i in range(0, N, 10):
        nums[i] = 1
    nums[50001] = 1
    return {"nums": nums, "k": 2}
