"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def _map(rng, n):
    # City `city` joins a random earlier city, with its road pointing either way at random.
    roads = []
    for city in range(1, n):
        other = rng.int(0, city - 1)
        roads.append([other, city] if rng.int(0, 1) == 0 else [city, other])
    rng.shuffle(roads)
    return roads


def random_small_tree(rng):
    n = rng.int(2, 12)
    return {"n": n, "connections": _map(rng, n)}


def random_mid_tree(rng):
    n = rng.int(100, 2000)
    return {"n": n, "connections": _map(rng, n)}


def large_random_tree(rng):
    return {"n": N, "connections": _map(rng, N)}


def large_line_random(rng):
    # One long line of cities, with the capital at one end and each arrow pointing either way.
    roads = []
    for city in range(N - 1):
        roads.append([city, city + 1] if rng.int(0, 1) == 0 else [city + 1, city])
    return {"n": N, "connections": roads}


def large_line_away(rng):
    # One long line where every arrow points away from the capital.
    return {"n": N, "connections": [[city, city + 1] for city in range(N - 1)]}


def large_star_inward(rng):
    # Every city has a road straight into the capital.
    return {"n": N, "connections": [[city, 0] for city in range(1, N)]}
