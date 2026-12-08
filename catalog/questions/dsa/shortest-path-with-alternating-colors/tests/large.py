"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def small_random(rng):
    red = [[rng.int(0, 6), rng.int(0, 6)] for _ in range(6)]
    blue = [[rng.int(0, 6), rng.int(0, 6)] for _ in range(6)]
    return {"n": 7, "red_edges": red, "blue_edges": blue}


def random_full(rng):
    # Random endpoints for every edge, so both colors reach most nodes at the limits.
    red = [[rng.int(0, 99), rng.int(0, 99)] for _ in range(400)]
    blue = [[rng.int(0, 99), rng.int(0, 99)] for _ in range(400)]
    return {"n": 100, "red_edges": red, "blue_edges": blue}


def alternating_chain(rng):
    # Node i to node i + 1, with the colors alternating along the chain. Node 99 is 99 edges away.
    red = [[i, i + 1] for i in range(0, 99, 2)]
    blue = [[i, i + 1] for i in range(1, 99, 2)]
    return {"n": 100, "red_edges": red, "blue_edges": blue}


def star_duplicates(rng):
    # Four hundred red edges leave node 0, so most targets repeat. Blue edges are random.
    red = [[0, rng.int(0, 99)] for _ in range(400)]
    blue = [[rng.int(0, 99), rng.int(0, 99)] for _ in range(400)]
    return {"n": 100, "red_edges": red, "blue_edges": blue}
