"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_hills(rng):
    # One hundred values drawn from the whole range.
    return {"nums": [rng.int(1, 100) for _ in range(100)]}


def alternating_large(rng):
    # Low and high in turn, so almost every position is a hill or a valley.
    return {"nums": [1 if i % 2 == 0 else 100 for i in range(100)]}


def long_runs(rng):
    # Random values, each repeated for a random stretch, so many groups are longer than one.
    nums = []
    while len(nums) < 100:
        value = rng.int(1, 100)
        for _ in range(rng.int(1, 5)):
            nums.append(value)
    return {"nums": nums[:100]}
