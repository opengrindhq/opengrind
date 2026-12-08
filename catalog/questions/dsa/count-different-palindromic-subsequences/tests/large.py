"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_text(rng):
    return {"s": "".join("abcd"[rng.int(0, 3)] for _ in range(N))}


def one_letter(rng):
    return {"s": "d" * N}


def repeated_block(rng):
    return {"s": "abcd" * (N // 4)}
