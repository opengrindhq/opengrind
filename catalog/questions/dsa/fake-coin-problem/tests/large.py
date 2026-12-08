# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def max_fake_first(rng):
    # The zero is the first entry, so every entry equals its index.
    return {"prefix_sums": [i for i in range(N)]}


def max_fake_last(rng):
    # The zero is the last entry: every earlier entry is one more than its index.
    return {"prefix_sums": [i + 1 for i in range(N - 1)] + [N - 1]}


def max_random_fake(rng):
    # The zero sits at a random position away from both ends.
    f = rng.int(1, N - 2)
    return {"prefix_sums": [i + 1 if i < f else i for i in range(N)]}
