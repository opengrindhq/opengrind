"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_pair(rng):
    s = [chr(97 + rng.int(0, 25)) for _ in range(1000)]
    t = s + [chr(97 + rng.int(0, 25))]
    rng.shuffle(t)
    return {"s": "".join(s), "t": "".join(t)}


def all_same(rng):
    return {"s": "q" * 1000, "t": "q" * 1001}
