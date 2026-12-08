N = 100000


def random_string(rng):
    return {"s": "".join([chr(97 + rng.int(0, 25)) for _ in range(N)]), "k": rng.int(40000, 60000)}


def descending_string(rng):
    # Runs of z down to a, repeated; k is the full length, so the whole string is sorted at the end.
    return {"s": "".join([chr(122 - i % 26) for i in range(N)]), "k": N}


def random_k_one(rng):
    return {"s": "".join([chr(97 + rng.int(0, 25)) for _ in range(N)]), "k": 1}
