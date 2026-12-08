"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_map(rng):
    n = 20000
    cost = [rng.int(0, 10000) for _ in range(n)]
    roads = []
    for i in range(1, n):
        roads += [i, rng.int(0, i - 1), rng.int(0, 10000)]
    for _ in range(20001):
        a = rng.int(0, n - 1)
        b = rng.int(0, n - 1)
        if a == b:
            b = (a + 1) % n
        roads += [a, b, rng.int(0, 10000)]
    return {"cost": cost, "roads": roads, "src": rng.int(0, n - 1), "dst": rng.int(0, n - 1)}


def chain_map(rng):
    # Cities form one long line in shuffled order, so the trip is 19999 steps deep.
    n = 20000
    perm = list(range(n))
    rng.shuffle(perm)
    cost = [rng.int(0, 10000) for _ in range(n)]
    roads = []
    for i in range(n - 1):
        roads += [perm[i], perm[i + 1], rng.int(0, 10000)]
    return {"cost": cost, "roads": roads, "src": perm[0], "dst": perm[n - 1]}


def split_map(rng):
    # Two separate halves with no road between them, so the destination is unreachable.
    n = 20000
    half = 10000
    cost = [rng.int(0, 10000) for _ in range(n)]
    roads = []
    for base in (0, half):
        for i in range(1, half):
            roads += [base + i, base + rng.int(0, i - 1), rng.int(0, 10000)]
        for _ in range(5000):
            a = base + rng.int(0, half - 1)
            b = base + rng.int(0, half - 1)
            if a == b:
                b = base + (a - base + 1) % half
            roads += [a, b, rng.int(0, 10000)]
    return {"cost": cost, "roads": roads, "src": 0, "dst": n - 1}
