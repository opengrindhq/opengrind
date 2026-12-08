"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROOMS = 100_000
QUERIES = 10_000
LIMIT = 10_000_000


def _queries(rng):
    return [[rng.int(1, LIMIT), rng.int(1, LIMIT)] for _ in range(QUERIES)]


def random_rooms(rng):
    ids = rng.sample(range(1, LIMIT + 1), ROOMS)
    rooms = [[room_id, rng.int(1, LIMIT)] for room_id in ids]
    return {"rooms": rooms, "queries": _queries(rng)}


def small_sizes(rng):
    ids = rng.sample(range(1, LIMIT + 1), ROOMS)
    rooms = [[room_id, rng.int(1, 10)] for room_id in ids]
    return {"rooms": rooms, "queries": _queries(rng)}


def dense_top(rng):
    rooms = [[LIMIT - i, rng.int(1, LIMIT)] for i in range(ROOMS)]
    return {"rooms": rooms, "queries": _queries(rng)}
