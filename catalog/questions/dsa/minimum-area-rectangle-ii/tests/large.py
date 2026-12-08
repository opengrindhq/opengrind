"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def scattered_grid(rng):
    # 50 distinct points scattered over a 61 by 61 grid: few of them line up, so a rectangle is rare.
    cells = rng.sample(range(61 * 61), 50)
    return {"points": [[c // 61, c % 61] for c in cells]}


def rotated_plus_scatter(rng):
    # One rectangle with sides (a, b) and (-b, a), placed so every corner is inside the limit,
    # then random points filling the rest of the 50.
    a, b = rng.int(1, 3000), rng.int(1, 3000)
    x0, y0 = rng.int(3000, 10000), rng.int(3000, 10000)
    pts = [[x0, y0], [x0 + a, y0 + b], [x0 - b, y0 + a], [x0 + a - b, y0 + a + b]]
    seen = {(x, y) for x, y in pts}
    while len(pts) < 50:
        p = (rng.int(0, 40000), rng.int(0, 40000))
        if p not in seen:
            seen.add(p)
            pts.append([p[0], p[1]])
    rng.shuffle(pts)
    return {"points": pts}


def lattice(rng):
    # A 10 by 5 lattice with random spacing: the small cells are rectangles of one shared area.
    s, t = rng.int(1, 4000), rng.int(1, 4000)
    pts = [[i * s, j * t] for i in range(10) for j in range(5)]
    rng.shuffle(pts)
    return {"points": pts}
