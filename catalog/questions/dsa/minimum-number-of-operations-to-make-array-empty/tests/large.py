"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    # Values spread over the whole range: almost every value appears once, so the answer is -1.
    return {"nums": [rng.int(1, 1_000_000) for _ in range(N)]}


def paired_groups(rng):
    # Distinct values, each repeated 2 to 5 times, so every value can be removed.
    sizes = []
    left = N
    while left > 0:
        size = min(rng.int(2, 5), left)
        if left - size == 1:
            size += 1
        sizes.append(size)
        left -= size
    values = rng.sample(range(1, 1_000_001), len(sizes))
    nums = []
    for value, size in zip(values, sizes):
        nums.extend([value] * size)
    rng.shuffle(nums)
    return {"nums": nums}


def all_max(rng):
    # Every entry is the largest value the input allows.
    return {"nums": [1_000_000] * N}
