N = 100_000


def random_text(rng):
    return {"s": "".join(chr(rng.int(97, 122)) for _ in range(N))}


def all_spaces(rng):
    return {"s": " " * N}


def all_letters(rng):
    return {"s": "a" * N}
