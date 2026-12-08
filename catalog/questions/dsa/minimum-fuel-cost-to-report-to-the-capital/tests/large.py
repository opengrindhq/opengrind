"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_tree(rng):
    # Each new city joins a random earlier city, with the two ends of each road in random order.
    roads = []
    for city in range(1, N):
        parent = rng.int(0, city - 1)
        roads.append([parent, city] if rng.int(0, 1) == 0 else [city, parent])
    return {"roads": roads, "seats": rng.int(1, 100000)}


def chain_one_seat(rng):
    # A straight line from the capital, one seat per car: the fuel is the sum of 1 to n - 1.
    return {"roads": [[city - 1, city] for city in range(1, N)], "seats": 1}


def chain_random_seats(rng):
    # The same straight line, with a random number of seats of at least two.
    return {"roads": [[city - 1, city] for city in range(1, N)], "seats": rng.int(2, 100000)}
