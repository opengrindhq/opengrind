"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def wide_range(rng):
    # A suffix of up to six digits, every digit within the limit, and a range that reaches toward 10^15.
    limit = rng.int(3, 9)
    head = rng.int(1, limit)
    tail = [str(rng.int(0, limit)) for _ in range(rng.int(2, 6))]
    s = str(head) + "".join(tail)
    finish = rng.int(10**14, 10**15)
    start = rng.int(1, finish)
    return {"start": start, "finish": finish, "limit": limit, "s": s}


def full_span(rng):
    # Every number from 1 to 10^15 that ends in 7: the count is about 10^14, past the 32-bit range.
    return {"start": 1, "finish": 10**15, "limit": 9, "s": "7"}
