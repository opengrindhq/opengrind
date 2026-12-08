"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

UPPER = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
LOWER = "abcdefghijklmnopqrstuvwxyz"


def random_queries(rng):
    def word(length):
        return "".join(UPPER[rng.int(0, 25)] if rng.int(0, 2) == 0 else LOWER[rng.int(0, 25)] for _ in range(length))
    pattern = "".join(UPPER[rng.int(0, 25)] for _ in range(rng.int(1, 10)))
    # Every other query is the pattern with lowercase letters added, so the answers mix true and false.
    queries = []
    for i in range(100):
        if i % 2 == 0:
            queries.append(insert_lowercase(rng, pattern, rng.int(len(pattern), 100)))
        else:
            queries.append(word(rng.int(1, 100)))
    return {"queries": queries, "pattern": pattern}


def insert_lowercase(rng, base, length):
    # Copy the base word and add lowercase letters at random places until it reaches the length.
    word = list(base)
    while len(word) < length:
        word.insert(rng.int(0, len(word)), LOWER[rng.int(0, 25)])
    return "".join(word)


def built_from_pattern(rng):
    pattern = "".join(UPPER[rng.int(0, 25)] for _ in range(50))
    return {"queries": [insert_lowercase(rng, pattern, 100) for _ in range(100)], "pattern": pattern}


def one_extra_capital(rng):
    # Each query holds the pattern's capitals plus one more capital letter, so each must be rejected.
    pattern = "".join(UPPER[rng.int(0, 25)] for _ in range(50))
    queries = []
    for _ in range(100):
        extra = UPPER[rng.int(0, 25)]
        word = insert_lowercase(rng, pattern, 99)
        spot = rng.int(0, len(word))
        queries.append(word[:spot] + extra + word[spot:])
    return {"queries": queries, "pattern": pattern}
