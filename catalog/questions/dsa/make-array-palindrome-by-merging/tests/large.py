# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100000


def random_big(rng):
    return {"arr": [rng.int(1, 1000000000) for _ in range(N)]}


def palindrome_big(rng):
    # Half random, then mirrored: the answer is 0 and the walk has to check every pair.
    half = [rng.int(1, 1000000000) for _ in range(N // 2)]
    return {"arr": half + half[::-1]}


def rising_big(rng):
    # Strictly rising values, all distinct and below 10^9.
    return {"arr": [i * 9999 + 1 for i in range(N)]}
