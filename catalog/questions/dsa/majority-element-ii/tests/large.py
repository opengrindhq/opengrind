"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def large_random(rng):
    return {"nums": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]}


def planted_large(rng):
    # 20,000 copies of one value, the rest random: only the planted value passes.
    values = [7] * 20_000 + [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N - 20_000)]
    rng.shuffle(values)
    return {"nums": values}


def three_values_large(rng):
    # Three values; the first two each fill more than a third, the third one falls just short.
    values = [-1_000_000_000] * 16_667 + [1_000_000_000] * 16_667 + [0] * 16_666
    rng.shuffle(values)
    return {"nums": values}
