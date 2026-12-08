"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 10**9


def random_rows(rng):
    # Reservations scattered over a billion rows: almost every row has at most one of them.
    seen, pairs = set(), []
    while len(pairs) < 10_000:
        pair = (rng.int(1, ROWS), rng.int(1, 10))
        if pair not in seen:
            seen.add(pair)
            pairs.append([pair[0], pair[1]])
    return {"n": ROWS, "reserved_seats": pairs}


def top_rows(rng):
    # The last thousand rows, six random seats each: the largest row numbers and seat values.
    population = [[row, seat] for row in range(ROWS - 999, ROWS + 1) for seat in range(1, 11)]
    return {"n": ROWS, "reserved_seats": rng.sample(population, 6_000)}
