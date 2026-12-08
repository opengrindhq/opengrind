"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_tree(rng):
    # Each person after the root hangs under a random earlier person, and every gene value is used once.
    parents = [-1] + [rng.int(0, i - 1) for i in range(1, N)]
    nums = rng.sample(range(1, 100_001), N)
    return {"parents": parents, "nums": nums}


def long_chain(rng):
    # One line of 100,000 people. The gene value 1 sits at the bottom, so every person has to be answered.
    parents = [-1] + list(range(N - 1))
    nums = [i + 2 for i in range(N - 1)] + [1]
    return {"parents": parents, "nums": nums}


def wide_star(rng):
    # Everyone hangs directly under the root, so each family is a single person except the root's.
    parents = [-1] + [0] * (N - 1)
    nums = rng.sample(range(1, 100_001), N)
    return {"parents": parents, "nums": nums}
