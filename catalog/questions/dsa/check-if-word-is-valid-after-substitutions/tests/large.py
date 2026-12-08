"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def nested_large(rng):
    # a repeated k times, then bc repeated k times: each block sits inside the next one.
    k = rng.int(6000, 6666)
    return {"s": "a" * k + "bc" * k}


def stray_large(rng):
    # The same nesting, but the last two letters are cb, so the word can't be built.
    k = rng.int(6000, 6666)
    return {"s": "a" * k + "bc" * (k - 1) + "cb"}


def insert_large(rng):
    # Start empty and insert abc at a random spot again and again.
    s = []
    for _ in range(6666):
        pos = rng.int(0, len(s))
        s[pos:pos] = ["a", "b", "c"]
    return {"s": "".join(s)}
