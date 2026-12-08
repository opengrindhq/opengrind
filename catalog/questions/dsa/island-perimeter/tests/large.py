"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def full_land(rng):
    return {"grid": [[1] * 100 for _ in range(100)]}


def snake(rng):
    # Full rows of land joined by a single connecting cell, alternating between the right and left ends.
    grid = []
    for r in range(100):
        if r % 2 == 0:
            grid.append([1] * 100)
        else:
            row = [0] * 100
            if (r // 2) % 2 == 0:
                row[99] = 1
            else:
                row[0] = 1
            grid.append(row)
    return {"grid": grid}
