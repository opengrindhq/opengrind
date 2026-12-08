"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pair(rng):
    # Any a from 0 to 100, with a b that keeps a valid string possible: b is at most twice a plus two,
    # and a is at most twice b plus two.
    a = rng.int(0, 100)
    b = rng.int(max(0, (a + 1) // 2 - 1), min(100, 2 * a + 2))
    return {"a": a, "b": b}


def skewed_at_limit(rng):
    # b sits at the limit; a is as small as the rule allows for that b.
    return {"a": rng.int(49, 99), "b": 100}
