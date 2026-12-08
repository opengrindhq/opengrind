"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LETTERS = "ACGT"


def random_dna(rng):
    return {"s": "".join(LETTERS[rng.int(0, 3)] for _ in range(N))}


def random_skewed(rng):
    # Mostly A, so many windows look alike and many pieces repeat.
    return {"s": "".join("AAAAAAAAGT"[rng.int(0, 9)] for _ in range(N))}


def repeating_block(rng):
    # One ten-letter block over and over: every window is one of ten pieces, each repeated many times.
    block = "".join(LETTERS[rng.int(0, 3)] for _ in range(10))
    return {"s": (block * (N // 10 + 1))[:N]}


def all_a_run(rng):
    return {"s": "A" * N}
