"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000
ALPHA = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"


def random_text(rng):
    return {"s": "".join(ALPHA[rng.int(0, 61)] for _ in range(N))}


def one_letter_run(rng):
    return {"s": "q" * N}


def cycling_text(rng):
    # Letters of the first 26 repeat in turn, so the top counts nearly tie.
    return {"s": "".join(ALPHA[i % 26] for i in range(N))}
