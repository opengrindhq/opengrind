"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_pair(rng):
    a = "".join([chr(97 + rng.int(0, 25)) for _ in range(2000)])
    b = "".join([chr(97 + rng.int(0, 25)) for _ in range(2000)])
    return {"str1": a, "str2": b}


def all_a_pair(rng):
    # Every position matches, so the answer is the full length.
    return {"str1": "a" * 2000, "str2": "a" * 2000}


def shifted_big(rng):
    # str2 holds a long piece of str1 surrounded by random noise.
    a = "".join([chr(97 + rng.int(0, 25)) for _ in range(2000)])
    head = "".join([chr(97 + rng.int(0, 25)) for _ in range(400)])
    tail = "".join([chr(97 + rng.int(0, 25)) for _ in range(100)])
    return {"str1": a, "str2": head + a[300:1800] + tail}


def alternating_pair(rng):
    # The two strings are shifted by one letter, so the answer is almost the full length.
    return {"str1": "ab" * 1000, "str2": "ba" * 1000}
