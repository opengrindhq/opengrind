"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_pairs(rng):
    # A third of the values appear twice, another third are missing, the rest appear once. Shuffled.
    values = list(range(1, N + 1))
    rng.shuffle(values)
    d = N // 3
    twice = values[:d]
    once = values[2 * d:]
    nums = twice + twice + once
    rng.shuffle(nums)
    return {"nums": nums}


def top_half_twice(rng):
    # Every value from 50,001 to 100,000 appears twice, largest first.
    return {"nums": [N - i // 2 for i in range(N)]}


def one_each(rng):
    # Every value appears once, in order. The answer is empty.
    return {"nums": list(range(1, N + 1))}
