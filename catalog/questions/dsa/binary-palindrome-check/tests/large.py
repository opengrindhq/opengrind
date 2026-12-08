"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_value(rng):
    return {"n": rng.int(1, 10**15)}


def random_palindrome(rng):
    # A 49-bit palindrome: the top bit is 1 and the rest is a random half, mirrored.
    half = [1] + [rng.int(0, 1) for _ in range(24)]
    bits = half + half[-2::-1]
    n = 0
    for bit in bits:
        n = n * 2 + bit
    return {"n": n}
