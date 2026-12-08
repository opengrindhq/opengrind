"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LIMIT = 10**9


def big_random(rng):
    return {"transactions": [[rng.int(0, LIMIT), rng.int(0, LIMIT)] for _ in range(100000)]}


def big_expensive(rng):
    # Every transaction costs the most and returns nothing, so the answer reaches 10^14.
    return {"transactions": [[LIMIT, 0] for _ in range(100000)]}


def big_gains(rng):
    # Every transaction returns at least its cost, so no money is ever lost.
    out = []
    for _ in range(100000):
        cost = rng.int(0, LIMIT)
        out.append([cost, rng.int(cost, LIMIT)])
    return {"transactions": out}
