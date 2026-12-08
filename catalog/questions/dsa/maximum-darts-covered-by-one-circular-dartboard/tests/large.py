"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_darts(rng):
    # Darts spread over the whole allowed square, with a radius anywhere from 1 to 5000.
    span = 20001
    cells = rng.sample(range(span * span), N)
    return {"darts": [[i // span - 10000, i % span - 10000] for i in cells], "r": rng.int(1, 5000)}


def clustered_darts(rng):
    # Darts packed into a box, with a board wide enough to hold a good share of them.
    span = 12001
    cells = rng.sample(range(span * span), N)
    return {"darts": [[i // span - 6000, i % span - 6000] for i in cells], "r": 3000}


def corner_band_darts(rng):
    # Darts crowded into one corner of the allowed square, with the widest board.
    cells = rng.sample(range(101 * 101), N)
    return {"darts": [[i // 101 - 10000, i % 101 + 9900] for i in cells], "r": 5000}
