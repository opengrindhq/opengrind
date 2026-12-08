"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def dense_16(rng):
    pairs = [(a, b) for a in range(1, 17) for b in range(a + 1, 17)]
    rng.shuffle(pairs)
    return {"n": 16, "roads": [[a, b, rng.int(1, 1000)] for a, b in pairs]}


def sparse_16(rng):
    order = list(range(1, 17))
    rng.shuffle(order)
    roads = []
    seen = set()
    for i in range(1, 16):
        a = order[i]
        b = order[rng.int(0, i - 1)]
        seen.add((min(a, b), max(a, b)))
        roads.append([a, b, rng.int(1, 1000)])
    for _ in range(10):
        a = rng.int(1, 16)
        b = rng.int(1, 16)
        key = (min(a, b), max(a, b))
        if a != b and key not in seen:
            seen.add(key)
            roads.append([a, b, rng.int(1, 1000)])
    return {"n": 16, "roads": roads}


def star_16(rng):
    center = rng.int(1, 16)
    return {"n": 16, "roads": [[center, v, rng.int(1, 1000)] for v in range(1, 17) if v != center]}
