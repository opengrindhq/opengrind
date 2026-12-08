"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def sorted_random(rng):
    letters = sorted(chr(97 + rng.int(0, 25)) for _ in range(10_000))
    letters[0] = "a"
    letters[-1] = "z"
    return {"letters": letters, "target": chr(97 + rng.int(0, 25))}


def big_run(rng):
    return {"letters": ["m"] * 9999 + ["z"], "target": "m"}


def big_wrap(rng):
    return {"letters": ["a"] * 5000 + ["b"] * 5000, "target": "b"}
