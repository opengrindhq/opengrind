"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
T_MAX = 1_000_000_000


def random_string(rng):
    return {
        "s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N)),
        "t": rng.int(1, T_MAX),
        "nums": [rng.int(1, 25) for _ in range(26)],
    }


def all_z(rng):
    return {"s": "z" * N, "t": T_MAX, "nums": [25] * 26}


def all_a(rng):
    # A rule that gives a different growth for each letter, repeating every three letters.
    return {"s": "a" * N, "t": T_MAX - 1, "nums": [25 - (i % 3) for i in range(26)]}
