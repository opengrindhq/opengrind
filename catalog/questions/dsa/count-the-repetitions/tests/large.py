"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_letters(rng):
    s1 = "".join("abc"[rng.int(0, 2)] for _ in range(100))
    s2 = "".join("abc"[rng.int(0, 2)] for _ in range(rng.int(2, 6)))
    return {"s1": s1, "n1": rng.int(999_000, 1_000_000), "s2": s2, "n2": rng.int(1, 1_000_000)}


def repeated_pair(rng):
    return {"s1": "ab" * 50, "n1": 1_000_000, "s2": "aab", "n2": rng.int(1, 1_000_000)}


def all_same(rng):
    return {"s1": "a" * 100, "n1": 1_000_000, "s2": "a" * 100, "n2": 1}
