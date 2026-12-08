"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_big(rng):
    return {"nums": [rng.int(-100_000, 100_000) for _ in range(N)]}


def nearly_sorted(rng):
    # Distinct values rising by 20 each step, then one stretch of them shuffled: the run is that stretch.
    values = [-100_000 + 20 * i for i in range(N)]
    start = rng.int(0, 4000)
    end = rng.int(start + 2, N - 1)
    block = values[start:end]
    rng.shuffle(block)
    values[start:end] = block
    return {"nums": values}


def descending_big(rng):
    # Every position is out of place, so the answer is the whole array.
    return {"nums": [100_000 - 20 * i for i in range(N)]}
