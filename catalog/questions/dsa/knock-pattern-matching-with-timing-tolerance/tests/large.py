N = 100_000


def matching_row(rng):
    n = 100_000
    pattern = [rng.int(10, 9000) for _ in range(n)]
    knocks = [0]
    t = 0
    for g in pattern:
        t += g + rng.int(-5, 5)
        knocks.append(t)
    return {"pattern": pattern, "knocks": knocks, "tolerance": 5}


def off_by_one_row(rng):
    n = 100_000
    pattern = [rng.int(10, 9000) for _ in range(n)]
    noise = [rng.int(-5, 5) for _ in range(n)]
    noise[rng.int(0, n - 1)] = 6
    knocks = [0]
    t = 0
    for g, e in zip(pattern, noise):
        t += g + e
        knocks.append(t)
    return {"pattern": pattern, "knocks": knocks, "tolerance": 5}


def even_row(rng):
    n = 100_000
    return {"pattern": [10_000] * n, "knocks": [i * 10_000 for i in range(n + 1)], "tolerance": 0}
