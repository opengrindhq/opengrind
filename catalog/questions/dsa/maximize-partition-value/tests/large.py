N = 100


def random_row(rng):
    return {"nums": [rng.int(-1000, 1000) for _ in range(N)], "k": rng.int(30, 60)}


def zigzag_row(rng):
    # Alternates between the two limits, so the best cuts sit at the peaks and troughs.
    return {"nums": [1000 if i % 2 == 0 else -1000 for i in range(N)], "k": rng.int(30, 60)}


def rising_row(rng):
    return {"nums": [i * 20 - 1000 for i in range(N)], "k": 50}
