def random_case(rng):
    return {"a": rng.int(1, 10**9), "b": rng.int(1, 10**9), "n": 5000}


def max_values(rng):
    return {"a": 10**9, "b": 10**9, "n": 5000}


def random_large(rng):
    return {"a": rng.int(1, 10**9), "b": rng.int(1, 10**9), "n": rng.int(4990, 5000)}
