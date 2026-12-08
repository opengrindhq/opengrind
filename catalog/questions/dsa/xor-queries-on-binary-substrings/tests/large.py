"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LENGTH = 10_000
QUERIES = 100_000


def random_bits(rng):
    s = "".join("1" if rng.int(0, 1) == 1 else "0" for _ in range(LENGTH))
    queries = []
    for _ in range(QUERIES):
        # Most queries get an answer: the target is the value of a real substring of up to 20 characters.
        start = rng.int(0, LENGTH - 1)
        length = rng.int(1, min(20, LENGTH - start))
        value = int(s[start:start + length], 2)
        first = rng.int(0, 1_000_000)
        queries.append([first, value ^ first])
    return {"s": s, "queries": queries}


def all_ones(rng):
    # A string of ones only matches targets of the form 2^k - 1, so most queries get no answer.
    queries = [[rng.int(0, 1_000_000_000), rng.int(0, 1_000_000_000)] for _ in range(QUERIES)]
    return {"s": "1" * LENGTH, "queries": queries}


def sparse_bits(rng):
    # About one character in eight is a one, and the queries are random, so most have no answer.
    s = "".join("1" if rng.int(1, 8) == 1 else "0" for _ in range(LENGTH))
    queries = [[rng.int(0, 1_000_000_000), rng.int(0, 1_000_000_000)] for _ in range(QUERIES)]
    return {"s": s, "queries": queries}
