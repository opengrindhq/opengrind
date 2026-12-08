# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100000


def random_list(rng):
    # Random lowercase words of length 0 to 20, so some are empty.
    return {"strings": [''.join(chr(97 + rng.int(0, 25)) for _ in range(rng.int(0, 20))) for _ in range(N)]}


def long_word(rng):
    # Short words, with one word at the limit of 100 letters.
    words = [chr(97 + rng.int(0, 25)) * rng.int(1, 8) for _ in range(N)]
    words[rng.int(0, N - 1)] = 'z' * 100
    return {"strings": words}


def all_empty(rng):
    # Every string is empty.
    return {"strings": [""] * N}
