"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def _binary_word(x):
    # Distinct numbers give distinct words, so the dictionary has no repeats.
    return bin(x)[2:].replace("0", "a").replace("1", "b")


def random_letters(rng):
    s = "".join("ab"[rng.int(0, 1)] for _ in range(N))
    dictionary = [_binary_word(x) for x in rng.sample(range(1, 2 ** 12), N)]
    return {"s": s, "dictionary": dictionary}


def all_a(rng):
    s = "a" * N
    dictionary = ["a" * length for length in range(1, N + 1)]
    return {"s": s, "dictionary": dictionary}


def mixed_words(rng):
    s = "".join("abc"[rng.int(0, 2)] for _ in range(N))
    words = set()
    while len(words) < N:
        length = rng.int(2, 4)
        words.add("".join("abc"[rng.int(0, 2)] for _ in range(length)))
    return {"s": s, "dictionary": sorted(words)}
