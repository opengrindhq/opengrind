"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_values(rng):
    return {"nums": [rng.int(0, 500) for _ in range(1000)]}


def small_range(rng):
    return {"nums": [rng.int(0, 3) for _ in range(1000)]}


def noisy_progression(rng):
    # A run of 120 numbers with a small step, placed at random spots among 880 random numbers.
    step = rng.int(1, 4)
    start = rng.int(0, 500 - 119 * step)
    slots = sorted(rng.sample(range(1000), 120))
    nums = [rng.int(0, 500) for _ in range(1000)]
    for k, pos in enumerate(slots):
        nums[pos] = start + step * k
    return {"nums": nums}
