"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

Cities 0 to 49,999 are used for the wandering parts of a route, and 50,000 to 99,999 only for the planted
shared run, so the two never meet and no city is listed twice in a row."""

HALF = 50_000


def wander(rng, length, low, high):
    # A route of `length` cities in [low, high), with no city repeated in a row.
    out = []
    prev = -1
    for _ in range(length):
        city = rng.int(low, high - 1)
        if city == prev:
            city = low + (city - low + 1) % (high - low)
        out.append(city)
        prev = city
    return out


def planted(rng, length):
    return wander(rng, length, HALF, 2 * HALF)


def two_long_routes(rng):
    shared = planted(rng, 300)
    first = wander(rng, 20_000, 0, HALF) + shared + wander(rng, 29_700, 0, HALF)
    second = wander(rng, 30_000, 0, HALF) + shared + wander(rng, 19_700, 0, HALF)
    return {"n": 2 * HALF, "paths": [first, second]}


def many_short_routes(rng):
    shared = planted(rng, 5)
    routes = []
    for _ in range(1000):
        head = rng.int(0, 94)
        routes.append(wander(rng, head, 0, HALF) + shared + wander(rng, 95 - head, 0, HALF))
    return {"n": 2 * HALF, "paths": routes}


def skewed_routes(rng):
    shared = planted(rng, 40)
    long_route = wander(rng, 50_000, 0, HALF) + shared + wander(rng, 48_960, 0, HALF)
    short_route = wander(rng, 960, 0, HALF) + shared
    return {"n": 2 * HALF, "paths": [long_route, short_route]}
