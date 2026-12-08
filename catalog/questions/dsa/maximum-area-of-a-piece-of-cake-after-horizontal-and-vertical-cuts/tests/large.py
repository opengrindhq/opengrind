"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_board(rng):
    h = rng.int(10**8, 10**9)
    w = rng.int(10**8, 10**9)
    horizontal = set()
    while len(horizontal) < 100_000:
        horizontal.add(rng.int(1, h - 1))
    vertical = set()
    while len(vertical) < 100_000:
        vertical.add(rng.int(1, w - 1))
    horizontal = list(horizontal)
    vertical = list(vertical)
    rng.shuffle(horizontal)
    rng.shuffle(vertical)
    return {"h": h, "w": w, "horizontal_cuts": horizontal, "vertical_cuts": vertical}


def huge_gaps(rng):
    # Every cut sits in the lower half of a 10^9 cake, so the bottom and right pieces are huge and their product overflows.
    horizontal = set()
    while len(horizontal) < 100_000:
        horizontal.add(rng.int(1, 500_000_000))
    vertical = set()
    while len(vertical) < 100_000:
        vertical.add(rng.int(1, 500_000_000))
    horizontal = list(horizontal)
    vertical = list(vertical)
    rng.shuffle(horizontal)
    rng.shuffle(vertical)
    return {"h": 10**9, "w": 10**9, "horizontal_cuts": horizontal, "vertical_cuts": vertical}


def spread_cuts(rng):
    # Horizontal cuts are evenly spaced; vertical cuts are random across the whole cake.
    horizontal = [i * 10_000 for i in range(1, 100_000)]
    rng.shuffle(horizontal)
    vertical = set()
    while len(vertical) < 100_000:
        vertical.add(rng.int(1, 10**9 - 1))
    vertical = list(vertical)
    rng.shuffle(vertical)
    return {"h": 10**9, "w": 10**9, "horizontal_cuts": horizontal, "vertical_cuts": vertical}
