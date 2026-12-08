# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 5000


def random_list(rng):
    return {"values": [rng.int(0, 10000) for _ in range(N)]}


def rising_list(rng):
    # Values climb from 0 to 9998, so every node has a larger node somewhere after it.
    return {"values": [2 * i for i in range(N)]}


def falling_list(rng):
    # Values fall from 10000 to 2, the largest value at the front.
    return {"values": [10000 - 2 * i for i in range(N)]}
