"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def even_spread(rng):
    return {"stones": [i * 10000 for i in range(100000)]}


def random_gaps(rng):
    stones = [0]
    for _ in range(99999):
        stones.append(stones[-1] + rng.int(1, 9999))
    return {"stones": stones}


def one_far_stone(rng):
    stones = [0]
    for _ in range(99998):
        stones.append(stones[-1] + rng.int(1, 10))
    stones.append(1000000000)
    return {"stones": stones}
