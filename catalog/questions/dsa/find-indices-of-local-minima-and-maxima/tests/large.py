# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
N = 100000
LIMIT = 1000000000


def random_big(rng):
    return {'arr': [rng.int(-LIMIT, LIMIT) for _ in range(N)]}


def zigzag_big(rng):
    # Alternating high and low values, so many indices are extrema.
    vals = []
    for i in range(N):
        if i % 2 == 0:
            vals.append(rng.int(0, LIMIT))
        else:
            vals.append(rng.int(-LIMIT, 0))
    return {'arr': vals}


def rising_big(rng):
    # Steadily rising values with random steps, so only the ends can be extrema.
    vals = []
    x = -LIMIT
    for _ in range(N):
        x += rng.int(1, 10000)
        vals.append(x)
    return {'arr': vals}


def flat_big(rng):
    # Every value at the limit: all ties, so both rows are -1.
    return {'arr': [LIMIT] * N}
