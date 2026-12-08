"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
N = 300_000


def dense_random(rng):
    s = "".join(LETTERS[rng.int(0, 51)] for _ in range(N))
    spaces = sorted(rng.sample(range(N), N // 2))
    return {"s": s, "spaces": spaces}


def all_positions(rng):
    # A space before every character: the output is twice as long as the input.
    return {"s": "a" * N, "spaces": list(range(N))}


def sparse_positions(rng):
    s = "".join(LETTERS[rng.int(0, 51)] for _ in range(N))
    return {"s": s, "spaces": [0, N // 2, N - 1]}
