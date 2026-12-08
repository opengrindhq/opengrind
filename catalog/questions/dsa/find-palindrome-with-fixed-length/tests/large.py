"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

QUERIES = 50_000


def random_queries(rng):
    return {
        "queries": [rng.int(1, 1_000_000_000) for _ in range(QUERIES)],
        "int_length": rng.int(1, 15),
    }


def long_queries(rng):
    # Queries up to 90,000,000: the fifteen-digit palindromes number exactly that many, so nearly every query
    # is a real answer, and a scan that walks from the smallest palindrome has to go a long way.
    return {
        "queries": [rng.int(1, 90_000_000) for _ in range(QUERIES)],
        "int_length": 15,
    }
