# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
# Points must be distinct, so a random point that repeats is drawn again.

def random_points(rng):
    seen = []
    while len(seen) < 10:
        p = [rng.int(-10000, 10000), rng.int(-10000, 10000)]
        if p not in seen:
            seen.append(p)
    return {'points': seen}


def small_grid(rng):
    cells = [[x, y] for x in range(5) for y in range(5)]
    return {'points': rng.sample(cells, 10)}


def two_lines(rng):
    pts = [[k, k] for k in range(-2, 3)] + [[k, 2 * k + 1] for k in range(1, 6)]
    rng.shuffle(pts)
    return {'points': pts}
