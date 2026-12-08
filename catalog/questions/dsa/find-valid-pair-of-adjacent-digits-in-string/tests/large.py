"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100


def random_digits(rng):
    return {"s": "".join(str(rng.int(1, 9)) for _ in range(N))}


def all_nines(rng):
    return {"s": "9" * N}


def valid_pair_at_end(rng):
    # The head uses only digits 4 to 9, so the pair at the end (a 1 then three 3s) is the first valid one.
    head = "".join(str(rng.int(4, 9)) for _ in range(N - 4))
    return {"s": head + "1333"}
