# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Every rate is a whole percent, so the gap is exact: principal times rate squared over 10000.


def random_rate(rng):
    r = rng.int(1, 100)
    d = 1
    while (d * r * r) % 10000 != 0:
        d += 1
    p = d * rng.int(1, 1000000 // d)
    return {"principal": p, "difference": p * r * r // 10000}


def high_rate(rng):
    r = rng.int(90, 100)
    d = 1
    while (d * r * r) % 10000 != 0:
        d += 1
    p = d * rng.int(1, 1000000 // d)
    return {"principal": p, "difference": p * r * r // 10000}


def low_rate(rng):
    r = rng.int(1, 9)
    d = 1
    while (d * r * r) % 10000 != 0:
        d += 1
    p = d * rng.int(1, 1000000 // d)
    return {"principal": p, "difference": p * r * r // 10000}
