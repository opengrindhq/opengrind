"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Every worker and bike position is distinct."""


def random_campus(rng):
    # 2000 different cells of the 1000 by 1000 campus: the first 1000 are workers, the rest bikes.
    cells = rng.sample(range(1_000_000), 2_000)
    points = [[c // 1000, c % 1000] for c in cells]
    return {"workers": points[:1000], "bikes": points[1000:]}


def clustered_campus(rng):
    # 2000 different cells packed into a 100 by 100 corner, so many pairs share a distance.
    cells = rng.sample(range(10_000), 2_000)
    points = [[c // 100, c % 100] for c in cells]
    return {"workers": points[:1000], "bikes": points[1000:]}


def corner_campus(rng):
    # Workers sit along the right edge and bikes along the left edge, so distances repeat a lot.
    workers = [[999, y] for y in range(1000)]
    bikes = [[0, y] for y in range(1000)]
    return {"workers": workers, "bikes": bikes}
