"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_stream(rng):
    return {"nums": [rng.int(0, 2) for _ in range(N)]}


def stacked_blocks(rng):
    # A third each of 0s, 1s and 2s: every 0 can start a run and the count runs far past the modulus.
    return {"nums": [0] * 33_333 + [1] * 33_333 + [2] * 33_334}


def sandwich(rng):
    # One 0 and one 2 at the ends, so every non-empty run of 1s between them is a special subsequence.
    return {"nums": [0] + [1] * (N - 2) + [2]}
