"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def long_run_same(rng):
    # One name over and over: every repeat has to climb past all the suffixes before it.
    return {"names": ["a"] * N}


def pool_random(rng):
    # A small pool that already holds bracketed names, so typed suffixes collide with generated ones.
    pool = ["p", "p(1)", "p(2)", "p(3)", "q", "q(1)"]
    return {"names": [pool[rng.int(0, len(pool) - 1)] for _ in range(N)]}


def random_words(rng):
    # About 800 different base names, each one coming back many times.
    return {"names": ["n" + str(rng.int(0, 799)) for _ in range(N)]}
