"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 2000


def random_big(rng):
    return {"nums": [rng.int(0, 1000) for _ in range(N)], "k": rng.int(0, 2048)}


def rising_big(rng):
    # Values rise slowly from 0 to 999, so many pairs repeat a value.
    return {"nums": [i * 1000 // N for i in range(N)], "k": 1024}


def equal_big(rng):
    # Every pair has XOR 0 and sum 2, which is prime.
    return {"nums": [1] * N, "k": 2}
