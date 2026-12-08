"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 10_000


def full_span(rng):
    # The widest spread allowed: k is one less than n, so every gap size from 1 to k is needed.
    return {"n": N, "k": N - 1}


def one_size(rng):
    # One gap size only: a plain climb is the answer, and every other shape fails.
    return {"n": N, "k": 1}


def random_k(rng):
    # Any k from 2 to N - 2, so the endpoints above are never repeated.
    return {"n": N, "k": rng.int(2, N - 2)}
