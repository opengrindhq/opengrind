"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 10_000
ALPHA = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"


def random_text(rng):
    return {"text": "".join(ALPHA[rng.int(0, len(ALPHA) - 1)] for _ in range(N))}


def digit_cycle(rng):
    return {"text": "".join(str(i % 10) for i in range(N))}


def repeat_z(rng):
    return {"text": "z" * N}
