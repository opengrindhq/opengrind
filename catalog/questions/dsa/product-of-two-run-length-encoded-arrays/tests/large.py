"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def random_pair(rng):
    a = []
    total = 0
    for _ in range(50000):
        f = rng.int(1, 10000)
        a.append([rng.int(-10000, 10000), f])
        total += f
    b = []
    left = total
    while left > 0:
        f = min(rng.int(1, 10000), left)
        b.append([rng.int(-10000, 10000), f])
        left -= f
    return {"a": a, "b": b}


def rising_pair(rng):
    # Values climb, wrap, and climb again, so the products keep changing.
    a = [[i % 20001 - 10000, 3] for i in range(50000)]
    b = [[(i * 3) % 20001 - 10000, 3] for i in range(50000)]
    return {"a": a, "b": b}


def full_pair(rng):
    # Every run has the largest value and count, and every product is -10^8.
    a = [[10000, 10000] for _ in range(10000)]
    b = [[-10000, 10000] for _ in range(10000)]
    return {"a": a, "b": b}
