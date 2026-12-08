"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

M = 50


def all_water(rng):
    return {"grid": [[0] * M for _ in range(M)]}


def full_land(rng):
    return {"grid": [[1] * M for _ in range(M)]}


def random_land(rng):
    return {"grid": [[1 if rng.int(0, 9) < 6 else 0 for _ in range(M)] for _ in range(M)]}


def snake(rng):
    # Every even row is land. Each odd row joins the land rows above and below it at alternating ends,
    # so the whole grid is one long winding island.
    grid = []
    for r in range(M):
        if r % 2 == 0:
            grid.append([1] * M)
        else:
            row = [0] * M
            row[M - 1 if (r // 2) % 2 == 0 else 0] = 1
            grid.append(row)
    return {"grid": grid}
