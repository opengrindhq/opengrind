"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200000
TOP = 10**9


def long_runs(rng):
    # Strictly increasing runs of random length, each starting at a random value, with resets to a new run.
    out = []
    value = rng.int(-TOP, TOP - 40)
    for _ in range(N):
        if rng.int(0, 9) == 0 or value + 40 > TOP:
            value = rng.int(-TOP, TOP - 40)
        else:
            value += rng.int(1, 40)
        out.append(value)
    return {"nums": out}


def long_rise(rng):
    # One strictly increasing run from one end of the range to the other.
    return {"nums": [-TOP + 5000 * i for i in range(N)]}


def all_equal(rng):
    # Every value at the largest limit: no two neighbours are strictly increasing.
    return {"nums": [TOP] * N}
