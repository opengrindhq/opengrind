"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 10**9


def dense_1_to_1000(rng):
    return {"arr": list(range(1, 1001))}


def random_1000_of_3000(rng):
    return {"arr": sorted(rng.sample(range(1, 3001), 1000))}


def fib_to_limit(rng):
    # Every Fibonacci number up to the limit is in the list, so a long chain is always there,
    # with enough random values mixed in to fill the list to 1000 values and hide it.
    fibs = [1, 2]
    while fibs[-1] + fibs[-2] <= LIMIT:
        fibs.append(fibs[-1] + fibs[-2])
    extra = rng.sample(range(1, LIMIT + 1), 1000 - len(fibs))
    return {"arr": sorted(set(fibs) | set(extra))}
