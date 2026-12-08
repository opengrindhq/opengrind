N = 100_000


def random_row(rng):
    return {"values": [rng.int(0, 2) for _ in range(N)]}


def alternating_row(rng):
    # Ones and twos strictly alternating, so half the 1-slots start with a 2.
    return {"values": [1 if i % 2 == 0 else 2 for i in range(N)]}


def sparse_row(rng):
    # Mostly zeros, with about one nonzero value in ten.
    return {"values": [rng.int(1, 2) if rng.int(0, 9) == 0 else 0 for _ in range(N)]}


def twos_first(rng):
    # Forty thousand 2s, twenty thousand 0s and forty thousand 1s, in a random order.
    values = [2] * 40_000 + [0] * 20_000 + [1] * 40_000
    rng.shuffle(values)
    return {"values": values}
