"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000


def random_big(rng):
    nums = [rng.int(1, 65_535) for _ in range(N)]
    return {"nums": nums, "k": rng.int(2_000, 6_666)}


def max_k(rng):
    # The longest window length allowed: three windows of 6,666 cover all but two numbers.
    nums = [rng.int(1, 65_535) for _ in range(N)]
    return {"nums": nums, "k": 6_666}


def all_max(rng):
    # Every value at the limit: every choice has the same total, so only the tie rule decides.
    return {"nums": [65_535] * N, "k": 3_000}
