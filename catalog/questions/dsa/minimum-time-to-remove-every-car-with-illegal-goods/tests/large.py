"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200_000


def all_ones(rng):
    # Every car holds illegal goods: the answer is one unit per car from one end.
    return {"s": "1" * N}


def sparse_ones(rng):
    # A few illegal cars spread far apart, so the middle of the train is mostly clean.
    cars = ["0"] * N
    for p in rng.sample(range(N), 300):
        cars[p] = "1"
    return {"s": "".join(cars)}


def random_bits(rng):
    return {"s": "".join("1" if rng.int(0, 1) else "0" for _ in range(N))}
