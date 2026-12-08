"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def alternating_max(rng):
    # Every neighbour differs, so every subarray is alternating: the answer is N * (N + 1) / 2.
    start = rng.int(0, 1)
    return {"nums": [(i + start) % 2 for i in range(N)]}


def random_binary(rng):
    return {"nums": [rng.int(0, 1) for _ in range(N)]}


def blocky_max(rng):
    # Runs of equal values, a few positions long, so the alternating runs stay short.
    nums = []
    value = rng.int(0, 1)
    for _ in range(N):
        nums.append(value)
        if rng.int(0, 2) == 0:
            value = 1 - value
    return {"nums": nums}
