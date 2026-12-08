"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _stones_from_gaps(rng, count, low, high):
    stones = [0]
    for _ in range(count - 1):
        stones.append(stones[-1] + rng.int(low, high))
    return stones


def random_small(rng):
    count = rng.int(1, 11)
    return {"stones": [0] + sorted(rng.sample(range(1, 40), count))}


def random_mid(rng):
    return {"stones": _stones_from_gaps(rng, 300, 1, 4)}


def dense_no_answer(rng):
    # Every position from 0 to 1,998 has a stone, so the frog has many routes to explore before it
    # gets stuck. The last stone is far beyond any jump it can make.
    return {"stones": list(range(0, 1999)) + [2147483647]}


def dense_answer(rng):
    return {"stones": list(range(0, 2000))}


def random_large(rng):
    return {"stones": _stones_from_gaps(rng, 2000, 1, 6)}
