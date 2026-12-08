"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_letters(rng):
    s = "".join("abcde"[rng.int(0, 4)] for _ in range(N))
    return {"s": s, "max_letters": 3, "min_size": 4, "max_size": 26}


def alphabet_repeat(rng):
    s = ("abcdefghijklmnopqrstuvwxyz" * (N // 26 + 1))[:N]
    return {"s": s, "max_letters": 2, "min_size": 1, "max_size": 26}


def same_letter(rng):
    return {"s": "z" * N, "max_letters": 1, "min_size": 1, "max_size": 26}
