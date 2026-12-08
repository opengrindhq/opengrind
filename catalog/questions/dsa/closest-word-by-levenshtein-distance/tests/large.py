# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_words(rng):
    alpha = "abcde"
    query = "".join(alpha[rng.int(0, 4)] for _ in range(rng.int(0, 20)))
    words = ["".join(alpha[rng.int(0, 4)] for _ in range(rng.int(0, 20))) for _ in range(1000)]
    return {"query": query, "words": words}


def long_words(rng):
    # Every word is 20 letters long, the query too: the largest sizes at once.
    alpha = "ab"
    query = "b" * 20
    words = ["".join(alpha[rng.int(0, 1)] for _ in range(20)) for _ in range(1000)]
    return {"query": query, "words": words}


def pool_words(rng):
    # A small pool of words repeated many times, so duplicates and ties are common.
    alpha = "xyz"
    pool = ["".join(alpha[rng.int(0, 2)] for _ in range(rng.int(0, 6))) for _ in range(8)]
    words = [pool[rng.int(0, 7)] for _ in range(1000)]
    query = "".join(alpha[rng.int(0, 2)] for _ in range(rng.int(0, 6)))
    return {"query": query, "words": words}
