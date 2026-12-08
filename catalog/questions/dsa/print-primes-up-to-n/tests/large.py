# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def max_limit(rng):
    return {"n": 100000}


def random_large(rng):
    return {"n": rng.int(60000, 99000)}


def prime_edge(rng):
    # 99991 is the largest prime below 100000, so the last candidate is prime.
    return {"n": 99991}
