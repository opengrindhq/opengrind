"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000
M = 100_000


def random_large(rng):
    return {"modulus": M, "values": [rng.int(0, M - 1) for _ in range(N)]}


def sorted_large(rng):
    # Already sorted, spread across the whole range, so the answer is 0 and the check must still pass every element.
    return {"modulus": M, "values": [i * (M - 1) // (N - 1) for i in range(N)]}


def zigzag_large(rng):
    # Every other value sits at the top of the range, so wrap-around matters at almost every step.
    return {"modulus": M, "values": [M - 1 if i % 2 == 0 else (i * 37) % M for i in range(N)]}
