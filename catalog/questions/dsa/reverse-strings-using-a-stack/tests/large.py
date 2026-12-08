ALPHA = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"


def random_strings(rng):
    return {"strings": ["".join(ALPHA[rng.int(0, 51)] for _ in range(10000)) for _ in range(10)]}


def cycling_strings(rng):
    return {"strings": ["".join(ALPHA[(i + k) % 52] for i in range(10000)) for k in range(10)]}


def odd_length_strings(rng):
    return {"strings": ["".join(ALPHA[rng.int(0, 25)] for _ in range(9999)) for _ in range(10)]}
