"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_small(rng):
    pattern = "".join("ab"[rng.int(0, 1)] for _ in range(20))
    s = "".join("xyz"[rng.int(0, 2)] for _ in range(20))
    return {"pattern": pattern, "s": s}


def built_match(rng):
    # Built from a real mapping (a to xy, b to z, c to ww), so the answer is yes and the search has work to do.
    mapping = {"a": "xy", "b": "z", "c": "ww"}
    pattern = "".join("abc"[rng.int(0, 2)] for _ in range(10))
    s = "".join(mapping[ch] for ch in pattern)
    return {"pattern": pattern, "s": s}
