# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
N = 100000


def random_array(rng):
    return {"arr": [rng.int(-100000, 100000) for _ in range(N)], "k": rng.int(1, N)}


def rising_array(rng):
    # Values climb steadily, so no single group stands out.
    return {"arr": [i * 2 - N for i in range(N)], "k": 50000}


def all_negative(rng):
    # Every value at the lower limit, and K equal to N: one group totalling -10,000,000,000.
    return {"arr": [-100000] * N, "k": N}
