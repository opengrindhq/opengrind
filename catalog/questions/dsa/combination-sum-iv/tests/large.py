"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def wide_values(rng):
    # 200 different values from 250 to 1000: a sequence that reaches 1000 has at most four of them.
    return {"nums": rng.sample(range(250, 1001), 200), "target": 1000}


def small_random(rng):
    # One small value (1 to 3) keeps the count above zero; the rest are bigger, so the order of the loops matters.
    nums = [rng.int(1, 3)] + rng.sample(range(4, 13), rng.int(2, 5))
    rng.shuffle(nums)
    return {"nums": nums, "target": rng.int(10, 30)}
