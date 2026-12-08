"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_row(rng):
    row = []
    for _ in range(10000):
        size = rng.int(1, 1000)
        row.append(size if rng.int(0, 1) == 0 else -size)
    return {"asteroids": row}


def right_row(rng):
    # Every asteroid moves right, so none ever meets another and the row comes back as it went in.
    return {"asteroids": [1 + i % 1000 for i in range(10000)]}


def wipe_out(rng):
    # 9,999 small asteroids move right, then one big asteroid moves left and destroys all of them.
    return {"asteroids": [1] * 9999 + [-1000]}
