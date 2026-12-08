"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_distinct(rng):
    return {"nums": rng.sample(range(-100_000, 100_001), N)}


def extremes_apart(rng):
    # The smallest value sits near the front and the largest near the back, so the cheapest cut
    # takes one from each end. Every other value is distinct and inside the limits.
    low, high = -100_000, 100_000
    p = rng.int(0, 999)
    q = rng.int(N - 1000, N - 1)
    values = rng.sample(range(-99_999, 100_000), N - 2)
    nums = []
    k = 0
    for i in range(N):
        if i == p:
            nums.append(low)
        elif i == q:
            nums.append(high)
        else:
            nums.append(values[k])
            k += 1
    return {"nums": nums}


def sorted_distinct(rng):
    return {"nums": sorted(rng.sample(range(-100_000, 100_001), N))}
