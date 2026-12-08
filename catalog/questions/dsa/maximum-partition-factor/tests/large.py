# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.

def random_cloud(rng):
    return {'xs': [rng.int(-10000, 10000) for _ in range(300)], 'ys': [rng.int(-10000, 10000) for _ in range(300)]}

def wide_line(rng):
    # 300 points on one flat line, 66 apart, from -10000 to 9734.
    return {'xs': [i * 66 - 10000 for i in range(300)], 'ys': [0] * 300}

def two_clusters(rng):
    # Two tight clusters at opposite corners, shuffled so the order gives nothing away.
    pts = [(rng.int(-10000, -9000), rng.int(-10000, -9000)) for _ in range(150)]
    pts += [(rng.int(9000, 10000), rng.int(9000, 10000)) for _ in range(150)]
    rng.shuffle(pts)
    return {'xs': [p[0] for p in pts], 'ys': [p[1] for p in pts]}
