# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 10000


def random_binary(rng):
    # Random 0s and 1s at the maximum length: a valid binary string.
    return {'bits': ''.join(str(rng.int(0, 1)) for _ in range(N))}


def bad_last(rng):
    # Random 0s and 1s, then one 2 at the very end.
    return {'bits': ''.join(str(rng.int(0, 1)) for _ in range(N - 1)) + '2'}


def all_ones(rng):
    # Every character is 1 at the maximum length.
    return {'bits': '1' * N}
