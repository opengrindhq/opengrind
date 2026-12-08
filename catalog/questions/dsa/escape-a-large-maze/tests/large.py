"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_open(rng):
    blocked = [[rng.int(0, 999999), rng.int(0, 999999)] for _ in range(200)]
    source = [rng.int(0, 999999), rng.int(0, 999999)]
    target = [rng.int(0, 999999), rng.int(0, 999999)]
    return {"blocked": blocked, "source": source, "target": target}


def ring_pocket(rng):
    # A square ring of 200 walls (51 cells a side) around the start: the start is closed in.
    cx, cy, half = 500000, 500000, 25
    walls = set()
    for t in range(-half, half + 1):
        walls.add((cx + t, cy - half))
        walls.add((cx + t, cy + half))
        walls.add((cx - half, cy + t))
        walls.add((cx + half, cy + t))
    blocked = [[x, y] for x, y in sorted(walls)]
    return {"blocked": blocked, "source": [cx, cy], "target": [rng.int(0, 999999), rng.int(0, 999999)]}


def diamond_pocket(rng):
    # A diagonal diamond of 200 walls around the start. Walls on diagonal steps still stop a walk that
    # moves only north, east, south and west.
    cx, cy, r = 400000, 600000, 50
    walls = set()
    for dx in range(-r, r + 1):
        dy = r - abs(dx)
        walls.add((cx + dx, cy + dy))
        walls.add((cx + dx, cy - dy))
    blocked = [[x, y] for x, y in sorted(walls)]
    return {"blocked": blocked, "source": [cx + rng.int(-5, 5), cy + rng.int(-5, 5)],
            "target": [rng.int(0, 999999), rng.int(0, 999999)]}
