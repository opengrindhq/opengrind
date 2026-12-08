# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_letters(rng):
    return {'s': ''.join([chr(97 + rng.int(0, 25)) for _ in range(100000)])}


def repeated_block(rng):
    # One random block of 1000 letters, repeated up to the maximum length.
    block = ''.join([chr(97 + rng.int(0, 25)) for _ in range(1000)])
    return {'s': block * 100}


def single_letter(rng):
    # The same letter 100,000 times: every doubling is allowed.
    return {'s': 'q' * 100000}
