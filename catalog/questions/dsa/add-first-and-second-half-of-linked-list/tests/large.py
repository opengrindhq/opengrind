# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100000


def random_digits(rng):
    return dict(head=[rng.int(0, 9) for _ in range(N)])


def all_nines(rng):
    # Every digit at the limit: the longest carry chain possible.
    return dict(head=[9] * N)


def random_odd(rng):
    # An odd count, so the middle node lands in the first half.
    return dict(head=[rng.int(0, 9) for _ in range(N - 1)])
