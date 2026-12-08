"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_queries(rng):
    # 10,000 queries with lengths and products spread over the whole range.
    return {"queries": [[rng.int(1, 10000), rng.int(1, 10000)] for _ in range(10000)]}


def square_queries(rng):
    # Products that are powers of two, so the largest exponents (up to 13) come up often.
    return {"queries": [[rng.int(1, 10000), 2 ** rng.int(0, 13)] for _ in range(10000)]}


def same_query(rng):
    # The same query again and again: the largest length with the largest power of two.
    return {"queries": [[10000, 8192] for _ in range(10000)]}
