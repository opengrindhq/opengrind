"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_letters(rng):
    s = "".join(chr(65 + rng.int(0, 25)) for _ in range(N))
    return {"s": s}


def all_same(rng):
    return {"s": "A" * N}


def shuffled_period(rng):
    letters = [chr(65 + i) for i in range(26)]
    rng.shuffle(letters)
    block = "".join(letters)
    return {"s": (block * (N // 26 + 1))[:N]}
