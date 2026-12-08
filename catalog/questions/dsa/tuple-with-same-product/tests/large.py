"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_distinct(rng):
    # 1000 distinct random values from 1 to 10^4.
    return {"nums": rng.sample(range(1, 10_001), N)}


def consecutive(rng):
    # The numbers 1 to 1000: a dense run where many products repeat.
    return {"nums": list(range(1, N + 1))}


def multiples_of_six(rng):
    # 6, 12, 18 and so on up to 6000, so products collide often.
    return {"nums": [6 * k for k in range(1, N + 1)]}


def top_end(rng):
    # The largest 1000 values allowed, 9001 to 10000, in random order.
    nums = list(range(9_001, 10_001))
    rng.shuffle(nums)
    return {"nums": nums}
