"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_word(rng):
    return {"s": "".join("a" if rng.int(0, 1) == 0 else "b" for _ in range(100))}


def sorted_block(rng):
    a_count = rng.int(1, 99)
    return {"s": "a" * a_count + "b" * (100 - a_count)}


def one_swap(rng):
    # One b sits before one a, far from both ends of the word.
    a_count = rng.int(1, 98)
    return {"s": "a" * a_count + "ba" + "b" * (98 - a_count)}
