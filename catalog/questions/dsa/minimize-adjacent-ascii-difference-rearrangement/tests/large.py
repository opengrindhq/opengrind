N = 100000


def random_printable(rng):
    return {"s": ''.join(chr(rng.int(32, 126)) for _ in range(N))}


def full_tilde(rng):
    return {"s": "~" * N}


def random_letters(rng):
    return {"s": ''.join(chr(97 + rng.int(0, 25)) for _ in range(N))}
