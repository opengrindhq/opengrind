"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def big_a(rng):
    # One long run of A: the most moves Alice can ever have.
    return {"colors": "A" * N}


def random_large(rng):
    return {"colors": "".join("AB"[rng.int(0, 1)] for _ in range(N))}


def long_runs(rng):
    # Runs of random length, alternating colours, so many triples of each colour appear.
    pieces = []
    color = 0
    while len(pieces) < N:
        pieces.extend("AB"[color] * rng.int(1, 40))
        color = 1 - color
    return {"colors": "".join(pieces[:N])}
