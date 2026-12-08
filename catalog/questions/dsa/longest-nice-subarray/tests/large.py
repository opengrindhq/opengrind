"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(1, 10**9) for _ in range(N)]}


def power_cycle(rng):
    # Powers of two that repeat every 30 values, starting at a random one. Only 30 bits exist below the limit,
    # so the longest pleasant part is exactly 30 values long.
    offset = rng.int(0, 29)
    return {"nums": [1 << ((i + offset) % 30) for i in range(N)]}


def small_values(rng):
    # Small values share bits often, so pleasant parts stay short and many of them tie for the best.
    return {"nums": [rng.int(1, 63) for _ in range(N)]}
