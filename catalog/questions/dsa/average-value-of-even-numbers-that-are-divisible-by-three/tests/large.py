"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_values(rng):
    return {"nums": [rng.int(1, 1000) for _ in range(N)]}


def top_values(rng):
    return {"nums": [rng.int(990, 1000) for _ in range(N)]}


def one_qualifier(rng):
    # Odd numbers only, then one even multiple of 6 put at a random position.
    nums = [2 * rng.int(0, 499) + 1 for _ in range(N)]
    nums[rng.int(0, N - 1)] = 6 * rng.int(1, 166)
    return {"nums": nums}
