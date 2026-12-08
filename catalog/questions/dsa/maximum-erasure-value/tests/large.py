"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def cycle_of_ten_thousand(rng):
    return {"nums": [i % 10_000 + 1 for i in range(N)]}


def random_values(rng):
    return {"nums": [rng.int(1, 10_000) for _ in range(N)]}


def shuffled_blocks(rng):
    block = list(range(1, 10_001))
    rng.shuffle(block)
    return {"nums": block * 10}
