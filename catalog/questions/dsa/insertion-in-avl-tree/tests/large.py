N = 10000


def rising_values(rng):
    return {"values": [i * 10 + 1 for i in range(N)]}


def falling_values(rng):
    return {"values": [100000 - i * 10 for i in range(N)]}


def random_values(rng):
    return {"values": [rng.int(1, 100000) for _ in range(N)]}


def dense_values(rng):
    return {"values": [rng.int(1, 50) for _ in range(N)]}


def limits_values(rng):
    return {"values": [1 if rng.int(0, 1) == 0 else 100000 for _ in range(N)]}
