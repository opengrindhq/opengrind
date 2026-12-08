"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 10**9
N = 14


def smooth_numbers(rng):
    # Powers of two and three times a power of two: most pairs divide one another, so many orderings work.
    pool = []
    p = 1
    while p <= LIMIT:
        pool.append(p)
        if 3 * p <= LIMIT:
            pool.append(3 * p)
        p *= 2
    pool.sort()
    return {"nums": rng.sample(pool, N)}


def powers_of_two(rng):
    return {"nums": [2 ** i for i in range(N)]}


def random_big(rng):
    nums = []
    while len(nums) < N:
        value = rng.int(1, LIMIT)
        if value not in nums:
            nums.append(value)
    return {"nums": nums}
