"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 10_000


def short_random(rng):
    length = rng.int(20, 40)
    return {"s": "".join(chr(97 + rng.int(0, 1)) for _ in range(length))}


def random_row(rng):
    return {"s": "".join(chr(97 + rng.int(0, 1)) for _ in range(N))}


def runs_row(rng):
    # Long blocks of one letter, so the single-letter centres are rare and the blocks are big.
    parts = []
    total = 0
    while total < N:
        length = min(rng.int(1, 400), N - total)
        parts.append(chr(97 + rng.int(0, 25)) * length)
        total += length
    return {"s": "".join(parts)}


def full_row(rng):
    # Every letter the same: the largest possible answer.
    return {"s": "z" * N}
