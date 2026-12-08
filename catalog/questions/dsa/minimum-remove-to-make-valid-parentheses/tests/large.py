"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_string(rng):
    pool = "()abc"
    return {"s": "".join(pool[rng.int(0, len(pool) - 1)] for _ in range(N))}


def deep_nest(rng):
    # One letter buried under a long run of brackets: exactly one opening bracket must go.
    return {"s": "(" * 50_000 + "a" + ")" * 49_999}
