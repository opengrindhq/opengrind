def random_cases(rng):
    rows = []
    for _ in range(10):
        rows.append([rng.int(-10**9, 10**9) for _ in range(4)] + [rng.int(0, 10**9) for _ in range(2)])
    return {'cases': rows}


def touch_cases(rng):
    rows = []
    for _ in range(10):
        r1 = rng.int(0, 500_000_000)
        r2 = rng.int(0, 500_000_000)
        s = r1 + r2
        x1 = rng.int(-1_000_000_000, 1_000_000_000 - s)
        y1 = rng.int(-1_000_000_000, 1_000_000_000)
        rows.append([x1, y1, x1 + s, y1, r1, r2])
    return {'cases': rows}


def nested_cases(rng):
    rows = []
    for _ in range(10):
        r1 = rng.int(100_000_000, 500_000_000)
        r2 = rng.int(0, r1 - 2)
        d = r1 - r2 - 1
        x1 = rng.int(-500_000_000, 500_000_000)
        y1 = rng.int(-500_000_000, 500_000_000)
        rows.append([x1, y1, x1 + d, y1, r1, r2])
    return {'cases': rows}
