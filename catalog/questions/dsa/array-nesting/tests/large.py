"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_permutation(rng):
    order = list(range(N))
    rng.shuffle(order)
    return {"nums": order}


def single_long_chain(rng):
    # Visit the positions in a random order, each pointing to the next one: one chain through all of them.
    order = list(range(N))
    rng.shuffle(order)
    nums = [0] * N
    for i in range(N):
        nums[order[i]] = order[(i + 1) % N]
    return {"nums": nums}


def paired_chains(rng):
    # Positions pair up and point at each other, so every set has exactly two values.
    order = list(range(N))
    rng.shuffle(order)
    nums = [0] * N
    for i in range(0, N, 2):
        a, b = order[i], order[i + 1]
        nums[a], nums[b] = b, a
    return {"nums": nums}
