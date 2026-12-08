"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100  # the most cities allowed


def dense_flights(rng):
    # Half of all possible ordered pairs get a flight: the most the limit allows, 4,950 flights.
    pairs = [[a, b] for a in range(N) for b in range(N) if a != b]
    chosen = rng.sample(pairs, 4950)
    flights = [[a, b, rng.int(1, 10000)] for a, b in chosen]
    rng.shuffle(flights)
    return {"n": N, "flights": flights, "src": 0, "dst": N - 1, "k": 97}


def chain_with_shortcuts(rng):
    # A single line of cities from 0 to 99, plus 200 random shortcuts that skip ahead or go back.
    chain = {(i, i + 1) for i in range(N - 1)}
    extra = set()
    while len(extra) < 200:
        a, b = rng.int(0, N - 1), rng.int(0, N - 1)
        if a != b and (a, b) not in chain:
            extra.add((a, b))
    flights = [[a, b, rng.int(1, 10000)] for a, b in sorted(chain | extra)]
    rng.shuffle(flights)
    return {"n": N, "flights": flights, "src": 0, "dst": N - 1, "k": 50}


def sparse_random(rng):
    # 300 random one-way flights between 100 cities, with a random start and destination.
    pairs = set()
    while len(pairs) < 300:
        a, b = rng.int(0, N - 1), rng.int(0, N - 1)
        if a != b:
            pairs.add((a, b))
    flights = [[a, b, rng.int(1, 10000)] for a, b in sorted(pairs)]
    rng.shuffle(flights)
    src = rng.int(0, N - 1)
    dst = rng.int(0, N - 1)
    while dst == src:
        dst = rng.int(0, N - 1)
    return {"n": N, "flights": flights, "src": src, "dst": dst, "k": 7}
