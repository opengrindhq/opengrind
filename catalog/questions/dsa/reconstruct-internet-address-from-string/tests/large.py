# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def letters(rng, n):
    return "".join([chr(rng.int(97, 122)) for _ in range(n)])


def long_context(rng):
    # 3 + 10 + 2 + 35 = 50 characters, with a context.
    return {"s": "ftp" + letters(rng, 10) + "ru" + letters(rng, 35)}


def long_domain(rng):
    # 4 + 44 + 2 = 50 characters, no context.
    return {"s": "http" + letters(rng, 44) + "ru"}


def mixed_long(rng):
    # 4 + 20 + 2 + 24 = 50 characters.
    return {"s": "http" + letters(rng, 20) + "ru" + letters(rng, 24)}
