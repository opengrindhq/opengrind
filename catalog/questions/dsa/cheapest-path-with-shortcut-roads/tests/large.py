"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected outputs are computed by the build, never written here."""

LIMIT = 100_000


def random_point(rng):
    return [rng.int(1, LIMIT), rng.int(1, LIMIT)]


def random_road(rng):
    return random_point(rng) + random_point(rng) + [rng.int(1, LIMIT)]


def random_map(rng):
    return {
        "start": random_point(rng),
        "goal": random_point(rng),
        "shortcuts": [random_road(rng) for _ in range(200)],
    }


def pricey_roads(rng):
    # Every shortcut costs the most allowed, so a shortcut only pays off when it saves more than its price.
    roads = [[rng.int(1, LIMIT), rng.int(1, LIMIT), rng.int(1, LIMIT), rng.int(1, LIMIT), LIMIT] for _ in range(200)]
    return {"start": [1, 1], "goal": [LIMIT, LIMIT], "shortcuts": roads}


def diagonal_roads(rng):
    # 199 shortcuts spread along the diagonal, in a shuffled order.
    roads = [[500 * i + 1, 500 * i + 1, 500 * i + 501, 500 * i + 1, rng.int(1, 1000)] for i in range(199)]
    rng.shuffle(roads)
    return {"start": [1, 1], "goal": [LIMIT, LIMIT], "shortcuts": roads}
