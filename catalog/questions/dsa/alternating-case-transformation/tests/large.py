N = 100000


def random_text(rng):
    chars = [chr(rng.int(32, 126)) for _ in range(N)]
    return {"s": ''.join(chars)}


def letters_run(rng):
    return {"s": "a" * N}


def edge_symbols(rng):
    # Only the two ends of the allowed range: a space (32) and a tilde (126). No letters at all.
    chars = [" " if rng.int(0, 1) == 0 else "~" for _ in range(N)]
    return {"s": ''.join(chars)}
