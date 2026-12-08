"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000
LIMIT = 10**9


def random_scatter(rng):
    # Distinct points anywhere in the allowed range.
    seen = set()
    points = []
    while len(points) < N:
        p = (rng.int(-LIMIT, LIMIT), rng.int(-LIMIT, LIMIT))
        if p not in seen:
            seen.add(p)
            points.append([p[0], p[1]])
    return {"points": points}


def antidiagonal_line(rng):
    # One falling line, with the points handed out in shuffled order.
    points = [[i * 1000000 - 500000000, 500000000 - i * 1000000] for i in range(N)]
    rng.shuffle(points)
    return {"points": points}


def grid_block(rng):
    # 1,000 of the 1,024 cells of a 32 by 32 grid, so most rows and columns share values.
    cells = rng.sample(range(1024), N)
    return {"points": [[c // 32, c % 32] for c in cells]}
